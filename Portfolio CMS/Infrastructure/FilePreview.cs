using System.IO.Compression;
using System.Text;
using System.Text.Encodings.Web;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using A = DocumentFormat.OpenXml.Drawing;
using S = DocumentFormat.OpenXml.Spreadsheet;
using W = DocumentFormat.OpenXml.Wordprocessing;

namespace PortfolioCms.Infrastructure;

/// <summary>
/// Shows task files inside the page (CMS and Employee Portal — the portal links this file).
/// Photos and PDFs are shown by the browser itself; Word (.docx), Excel (.xlsx / .csv), PowerPoint (.pptx), text and ZIP
/// files are turned into simple, safe HTML here (every piece of text is HTML-encoded; no scripts are ever produced).
/// Old Office files (.doc / .xls / .ppt) can't be read in a browser, so they are offered as a download.
/// </summary>
public static class FilePreview
{
    const int MaxRows = 500, MaxCols = 40, MaxSheets = 12, MaxSlides = 80;
    const long MaxImageBytes = 4 * 1024 * 1024, MaxTextBytes = 1024 * 1024;

    /// <summary>image, pdf, html (converted here) or none (download only).</summary>
    public static string Mode(string fileName) => Path.GetExtension(fileName).ToLowerInvariant() switch
    {
        ".jpg" or ".jpeg" or ".jfif" or ".png" or ".gif" or ".webp" => "image",
        ".pdf" => "pdf",
        ".docx" or ".xlsx" or ".pptx" or ".csv" or ".txt" or ".zip" => "html",
        _ => "none",
    };

    static string E(string? s) => HtmlEncoder.Default.Encode(s ?? "");

    /// <summary>Turns the file into HTML. Never throws: a broken file gives a friendly message.</summary>
    public static string ToHtml(string path, string fileName)
    {
        try
        {
            return Path.GetExtension(fileName).ToLowerInvariant() switch
            {
                ".docx" => Word(path),
                ".xlsx" => Excel(path),
                ".pptx" => PowerPoint(path),
                ".csv" => Csv(path),
                ".txt" => Text(path),
                ".zip" => Zip(path),
                _ => "",
            };
        }
        catch (Exception)
        {
            return """<div class="pv-note">This file couldn't be opened for preview — it may be damaged or protected. Use <b>Download</b> to open it on your computer.</div>""";
        }
    }

    // ───────── Word (.docx) ─────────

    static string Word(string path)
    {
        using var doc = WordprocessingDocument.Open(path, false);
        var main = doc.MainDocumentPart ?? throw new InvalidDataException();
        var body = main.Document?.Body ?? throw new InvalidDataException();
        var sb = new StringBuilder("""<article class="pv-doc">""");
        var inList = false;
        foreach (var el in body.ChildElements)
        {
            if (el is W.Paragraph p)
            {
                var isList = p.ParagraphProperties?.NumberingProperties is not null;
                if (isList && !inList) { sb.Append("<ul>"); inList = true; }
                if (!isList && inList) { sb.Append("</ul>"); inList = false; }
                var html = Runs(p, main);
                var style = p.ParagraphProperties?.ParagraphStyleId?.Val?.Value ?? "";
                var tag = isList ? "li"
                    : style.StartsWith("Title", StringComparison.OrdinalIgnoreCase) || style.Equals("Heading1", StringComparison.OrdinalIgnoreCase) ? "h1"
                    : style.Equals("Heading2", StringComparison.OrdinalIgnoreCase) || style.Equals("Subtitle", StringComparison.OrdinalIgnoreCase) ? "h2"
                    : style.StartsWith("Heading", StringComparison.OrdinalIgnoreCase) ? "h3" : "p";
                var align = p.ParagraphProperties?.Justification?.Val?.Value;
                var css = align == W.JustificationValues.Center ? " style=\"text-align:center\"" : align == W.JustificationValues.Right ? " style=\"text-align:right\"" : "";
                sb.Append($"<{tag}{css}>{(html.Length == 0 ? "&nbsp;" : html)}</{tag}>");
            }
            else if (el is W.Table t)
            {
                if (inList) { sb.Append("</ul>"); inList = false; }
                sb.Append("<div class=\"pv-scroll\"><table>");
                foreach (var row in t.Elements<W.TableRow>())
                {
                    sb.Append("<tr>");
                    foreach (var cell in row.Elements<W.TableCell>())
                        sb.Append("<td>").Append(string.Join("<br>", cell.Elements<W.Paragraph>().Select(cp => Runs(cp, main)))).Append("</td>");
                    sb.Append("</tr>");
                }
                sb.Append("</table></div>");
            }
        }
        if (inList) sb.Append("</ul>");
        return sb.Append("</article>").ToString();
    }

    /// <summary>The text of a paragraph with bold / italic / underline, line breaks and pictures.</summary>
    static string Runs(OpenXmlElement p, OpenXmlPartContainer part)
    {
        var sb = new StringBuilder();
        foreach (var r in p.Descendants<W.Run>())
        {
            var rp = r.RunProperties;
            bool b = rp?.Bold is { } bo && (bo.Val?.Value ?? true), i = rp?.Italic is { } it && (it.Val?.Value ?? true), u = rp?.Underline is not null;
            foreach (var c in r.ChildElements)
            {
                switch (c)
                {
                    case W.Text tx:
                        var s = E(tx.Text);
                        if (u) s = $"<u>{s}</u>";
                        if (i) s = $"<i>{s}</i>";
                        if (b) s = $"<b>{s}</b>";
                        sb.Append(s);
                        break;
                    case W.TabChar: sb.Append("&emsp;"); break;
                    case W.Break or W.CarriageReturn: sb.Append("<br>"); break;
                    case W.Drawing d:
                        foreach (var blip in d.Descendants<A.Blip>()) sb.Append(Picture(part, blip.Embed?.Value));
                        break;
                }
            }
        }
        return sb.ToString();
    }

    /// <summary>A picture inside the document, as an inline data: image (only common photo types, max 4 MB).</summary>
    static string Picture(OpenXmlPartContainer part, string? relId)
    {
        if (string.IsNullOrEmpty(relId)) return "";
        try
        {
            if (part.GetPartById(relId) is not ImagePart img) return "";
            var type = img.ContentType;
            if (type is not ("image/png" or "image/jpeg" or "image/gif" or "image/webp")) return "<span class=\"pv-img-missing\">[picture]</span>";
            using var s = img.GetStream();
            using var ms = new MemoryStream();
            s.CopyTo(ms);
            if (ms.Length > MaxImageBytes) return "<span class=\"pv-img-missing\">[large picture]</span>";
            return $"<img src=\"data:{type};base64,{Convert.ToBase64String(ms.ToArray())}\" alt=\"\">";
        }
        catch { return ""; }
    }

    // ───────── Excel (.xlsx) ─────────

    static string Excel(string path)
    {
        using var doc = SpreadsheetDocument.Open(path, false);
        var wb = doc.WorkbookPart ?? throw new InvalidDataException();
        var shared = wb.SharedStringTablePart?.SharedStringTable?.Elements<S.SharedStringItem>().Select(x => x.InnerText).ToList() ?? [];
        var sheets = wb.Workbook?.Sheets?.Elements<S.Sheet>().Take(MaxSheets).ToList() ?? [];
        var sb = new StringBuilder();
        if (sheets.Count > 1)
        {
            sb.Append("<nav class=\"pv-tabs\">");
            for (var k = 0; k < sheets.Count; k++) sb.Append($"<a href=\"#sheet{k}\">{E(sheets[k].Name?.Value)}</a>");
            sb.Append("</nav>");
        }
        for (var k = 0; k < sheets.Count; k++)
        {
            if (wb.GetPartById(sheets[k].Id!.Value!) is not WorksheetPart ws) continue;
            var rows = ws.Worksheet.Descendants<S.Row>().Take(MaxRows).ToList();
            var grid = new List<(uint Row, Dictionary<int, string> Cells)>();
            var maxCol = 0;
            foreach (var row in rows)
            {
                var cells = new Dictionary<int, string>();
                var next = 0;
                foreach (var c in row.Elements<S.Cell>())
                {
                    var col = c.CellReference?.Value is string rf ? ColumnIndex(rf) : next;
                    next = col + 1;
                    if (col >= MaxCols) continue;
                    cells[col] = CellText(c, shared);
                    maxCol = Math.Max(maxCol, col + 1);
                }
                grid.Add((row.RowIndex?.Value ?? (uint)(grid.Count + 1), cells));
            }
            sb.Append($"<section class=\"pv-sheet\" id=\"sheet{k}\"><h2>{E(sheets[k].Name?.Value)}</h2>");
            if (grid.Count == 0 || maxCol == 0) { sb.Append("<p class=\"pv-note\">This sheet is empty.</p></section>"); continue; }
            sb.Append("<div class=\"pv-scroll\"><table class=\"pv-grid\"><thead><tr><th></th>");
            for (var c = 0; c < maxCol; c++) sb.Append($"<th>{ColumnName(c)}</th>");
            sb.Append("</tr></thead><tbody>");
            foreach (var (rowNo, cells) in grid)
            {
                sb.Append($"<tr><th>{rowNo}</th>");
                for (var c = 0; c < maxCol; c++) sb.Append("<td>").Append(E(cells.GetValueOrDefault(c))).Append("</td>");
                sb.Append("</tr>");
            }
            sb.Append("</tbody></table></div>");
            if (rows.Count >= MaxRows) sb.Append($"<p class=\"pv-note\">Showing the first {MaxRows} rows. Download the file to see everything.</p>");
            sb.Append("</section>");
        }
        return sb.ToString();
    }

    static string CellText(S.Cell c, List<string> shared)
    {
        var v = c.CellValue?.Text ?? "";
        var t = c.DataType?.Value;
        if (t == S.CellValues.SharedString) return int.TryParse(v, out var i) && i < shared.Count ? shared[i] : "";
        if (t == S.CellValues.InlineString) return c.InlineString?.InnerText ?? "";
        if (t == S.CellValues.Boolean) return v == "1" ? "TRUE" : "FALSE";
        return v;
    }

    static int ColumnIndex(string reference)
    {
        var n = 0;
        foreach (var ch in reference) { if (!char.IsLetter(ch)) break; n = n * 26 + (char.ToUpperInvariant(ch) - 'A' + 1); }
        return Math.Max(0, n - 1);
    }

    static string ColumnName(int index)
    {
        var s = "";
        for (var n = index + 1; n > 0; n = (n - 1) / 26) s = (char)('A' + (n - 1) % 26) + s;
        return s;
    }

    // ───────── PowerPoint (.pptx) ─────────

    static string PowerPoint(string path)
    {
        using var doc = PresentationDocument.Open(path, false);
        var pres = doc.PresentationPart ?? throw new InvalidDataException();
        var ids = pres.Presentation?.SlideIdList?.Elements<DocumentFormat.OpenXml.Presentation.SlideId>().Take(MaxSlides).ToList() ?? [];
        var sb = new StringBuilder("<div class=\"pv-slides\">");
        var n = 0;
        foreach (var id in ids)
        {
            if (id.RelationshipId?.Value is not string rel || pres.GetPartById(rel) is not SlidePart slide) continue;
            n++;
            sb.Append($"<section class=\"pv-slide\"><span class=\"pv-slide-no\">Slide {n}</span>");
            var first = true;
            foreach (var para in slide.Slide.Descendants<A.Paragraph>())
            {
                var text = string.Concat(para.Descendants<A.Text>().Select(x => x.Text));
                if (string.IsNullOrWhiteSpace(text)) continue;
                sb.Append(first ? $"<h2>{E(text)}</h2>" : $"<p>{E(text)}</p>");
                first = false;
            }
            var pics = slide.Slide.Descendants<A.Blip>().Select(b => Picture(slide, b.Embed?.Value)).Where(x => x.StartsWith("<img")).Take(6).ToList();
            if (pics.Count > 0) sb.Append("<div class=\"pv-slide-pics\">").Append(string.Concat(pics)).Append("</div>");
            if (first && pics.Count == 0) sb.Append("<p class=\"pv-note\">(No text on this slide)</p>");
            sb.Append("</section>");
        }
        if (n == 0) sb.Append("<p class=\"pv-note\">No slides found.</p>");
        sb.Append("</div><p class=\"pv-note\">Slide text and pictures are shown; the exact design and layout appear when you open the downloaded file.</p>");
        return sb.ToString();
    }

    // ───────── CSV / text / ZIP ─────────

    static string ReadText(string path)
    {
        using var s = File.OpenRead(path);
        var buf = new byte[Math.Min(s.Length, MaxTextBytes)];
        var read = s.Read(buf, 0, buf.Length);
        return Encoding.UTF8.GetString(buf, 0, read).TrimStart('﻿');
    }

    static string Text(string path)
    {
        var text = ReadText(path);
        var note = new FileInfo(path).Length > MaxTextBytes ? "<p class=\"pv-note\">Showing the first 1 MB. Download the file to see everything.</p>" : "";
        return $"<pre class=\"pv-text\">{E(text)}</pre>{note}";
    }

    static string Csv(string path)
    {
        var rows = new List<List<string>>();
        var row = new List<string>(); var cell = new StringBuilder(); var quoted = false;
        foreach (var ch in ReadText(path) + "\n")
        {
            if (quoted) { if (ch == '"') quoted = false; else cell.Append(ch); continue; }
            switch (ch)
            {
                case '"': quoted = true; break;
                case ',' or ';' or '\t': row.Add(cell.ToString()); cell.Clear(); break;
                case '\r': break;
                case '\n':
                    row.Add(cell.ToString()); cell.Clear();
                    if (row.Any(x => x.Length > 0)) rows.Add(row);
                    row = [];
                    if (rows.Count >= MaxRows) goto done;
                    break;
                default: cell.Append(ch); break;
            }
        }
        done:
        if (rows.Count == 0) return "<p class=\"pv-note\">This file is empty.</p>";
        var sb = new StringBuilder("<div class=\"pv-scroll\"><table class=\"pv-grid\"><thead><tr>");
        foreach (var h in rows[0].Take(MaxCols)) sb.Append($"<th>{E(h)}</th>");
        sb.Append("</tr></thead><tbody>");
        foreach (var r in rows.Skip(1))
        {
            sb.Append("<tr>");
            foreach (var c in r.Take(MaxCols)) sb.Append($"<td>{E(c)}</td>");
            sb.Append("</tr>");
        }
        return sb.Append("</tbody></table></div>").ToString();
    }

    static string Zip(string path)
    {
        using var zip = ZipFile.OpenRead(path);
        var files = zip.Entries.Where(e => !string.IsNullOrEmpty(e.Name)).Take(1000).ToList();
        var sb = new StringBuilder($"<h2>{files.Count} file{(files.Count == 1 ? "" : "s")} inside</h2><div class=\"pv-scroll\"><table class=\"pv-grid\"><thead><tr><th>Name</th><th>Size</th></tr></thead><tbody>");
        foreach (var e in files) sb.Append($"<tr><td>{E(e.FullName)}</td><td>{TaskFiles.Size(e.Length)}</td></tr>");
        return sb.Append("</tbody></table></div><p class=\"pv-note\">Download the ZIP to open the files inside.</p>").ToString();
    }
}

/// <summary>What the preview page needs. FileUrl is the download address (…?view=true shows photos / PDFs in the page).</summary>
public record FilePreviewVm(PortfolioCms.Models.TaskAttachment File, string Mode, string Html, string FileUrl);
