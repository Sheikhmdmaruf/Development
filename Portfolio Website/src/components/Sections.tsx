import { useEffect, useRef, useState, type CSSProperties, type ReactNode } from 'react';
import { Link } from 'react-router-dom';
import { FAQ, REVIEWS } from '../data/content';
import { ArrowLeft, ArrowRight, ArrowUpRight, Close, Plus, Quote, Star } from './Icons';
import Reveal from './Reveal';

/** Section heading: title + text on the left, optional action on the right. */
export function SectionHead({ title, text, action, className = '' }: { title: string; text?: string; action?: ReactNode; className?: string }) {
  return (
    <Reveal className={`head ${className}`.trim()}>
      <div><h2>{title}</h2>{text && <p>{text}</p>}</div>
      {action}
    </Reveal>
  );
}

/** Small "All work ↗" style link used in More work / Related work / Keep reading. */
export const TextLink = ({ to, children }: { to: string; children: ReactNode }) => (
  <Link to={to} className="text-link">{children} <ArrowUpRight /></Link>
);

/** "Kind words" — sample reviews in an endless ticker. */
export function Reviews() {
  const [open, setOpen] = useState<number | null>(null);
  // Second copy keeps the ticker endless; it is skipped by keyboard and screen readers.
  const cards = (copy: string) => REVIEWS.map((r, i) => (
    <button type="button" className="panel tcard" key={copy + i} onClick={() => setOpen(i)}
      aria-label={`Read ${r.n}'s review`} {...(copy === 'b' ? { tabIndex: -1, 'aria-hidden': true } : {})}>
      <div className="tpanel"><Quote /><p className="tquote">{r.q}</p></div>
      <div className="tstrip">
        <i style={{ '--a': r.a, '--b': r.b } as CSSProperties} />
        <div><div className="tname">{r.n}</div><div className="trole">{r.r}<span className="dot-sep" />{r.co}</div></div>
      </div>
    </button>
  ));
  const avatars = [['#dc9058', '#6b3416'], ['#7f7bff', '#3b2bd6'], ['#4ade80', '#0e9f6e'], ['#fbbf24', '#d97706']];
  return (
    // TODO: replace sample reviews with real client reviews (e.g. from Fiverr)
    <section id="reviews">
      <SectionHead title="Kind words" text="What clients say after working together." action={
        <div className="rating">
          <div className="ravatars">{avatars.map(([a, b]) => <i key={a} style={{ '--a': a, '--b': b } as CSSProperties} />)}</div>
          <div className="rtext"><b><Star />5.0</b>Sample reviews: real ones coming</div>
        </div>
      } />
      <Reveal className="shell tshell">
        <div className="ttrack">{cards('a')}{cards('b')}</div>
      </Reveal>
      <ReviewDialog index={open} onChange={setOpen} />
    </section>
  );
}

/** Popup with one full review. ← → (buttons or keys) move between reviews; Esc, × or a click outside closes it. */
function ReviewDialog({ index, onChange }: { index: number | null; onChange: (i: number | null) => void }) {
  const ref = useRef<HTMLDialogElement>(null);
  const count = REVIEWS.length;

  useEffect(() => {
    const d = ref.current;
    if (!d) return;
    if (index !== null && !d.open) d.showModal();
    if (index === null && d.open) d.close();
  }, [index]);

  const r = index === null ? undefined : REVIEWS[index];
  const step = (by: number) => onChange(((index ?? 0) + by + count) % count);

  return (
    <dialog ref={ref} className="rdialog" aria-labelledby="rdialog-name" onClose={() => onChange(null)}
      onClick={e => { if (e.target === e.currentTarget) onChange(null); }}
      onKeyDown={e => {
        if (e.key === 'ArrowRight') { e.preventDefault(); step(1); }
        if (e.key === 'ArrowLeft') { e.preventDefault(); step(-1); }
      }}>
      {r && (
        <div className="panel rdialog-box">
          <button type="button" className="rdialog-close" onClick={() => onChange(null)} aria-label="Close"><Close /></button>
          <div className="rdialog-body">
            <div className="rdialog-stars" aria-label="5 out of 5 stars">{[0, 1, 2, 3, 4].map(k => <Star key={k} size={16} />)}</div>
            <Quote />
            <p className="rdialog-quote">{r.q}</p>
          </div>
          <div className="rdialog-foot">
            <i style={{ '--a': r.a, '--b': r.b } as CSSProperties} />
            <div className="rdialog-who">
              <div className="tname" id="rdialog-name">{r.n}</div>
              <div className="trole">{r.r}<span className="dot-sep" />{r.co}</div>
            </div>
            {count > 1 && (
              <div className="rdialog-nav">
                <span className="rdialog-count">{(index ?? 0) + 1} / {count}</span>
                <button type="button" onClick={() => step(-1)} aria-label="Previous review"><ArrowLeft size={16} /></button>
                <button type="button" onClick={() => step(1)} aria-label="Next review"><ArrowRight size={16} /></button>
              </div>
            )}
          </div>
        </div>
      )}
    </dialog>
  );
}

/** FAQ accordion — only one question open at a time. */
export function FaqList() {
  const [open, setOpen] = useState(0);
  return (
    <div className="faq">
      {FAQ.map(([pill, q, a], i) => (
        <details className="panel" key={q} open={open === i}
          onToggle={e => {
            const isOpen = (e.currentTarget as HTMLDetailsElement).open;
            if (isOpen) setOpen(i); else if (open === i) setOpen(-1);
          }}>
          <summary><span className="q"><span className="pill">{pill}</span>{q}</span><Plus /></summary>
          <p>{a}</p>
        </details>
      ))}
    </div>
  );
}
