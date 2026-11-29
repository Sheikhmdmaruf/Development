/* ======================================================
   LIVE CONTENT FROM THE ADMIN DASHBOARD
   When VITE_ADMIN_API_URL and VITE_SITE_KEY are set (see .env.example),
   the site loads projects, services, posts, reviews, FAQ and settings
   from the dashboard before the first render, and the contact form
   sends inquiries to the dashboard.
   Without them — or if the dashboard can't be reached — the site
   uses the content in this folder, so it never breaks.
   ====================================================== */
import { POSTS, PROJECTS, REVIEWS, SERVICES, FAQ, TOOLS, EXPERIENCE, SOCIALS, setContactEmail, CONTACT_EMAIL } from './content';
import { CASES } from './cases';
import { ARTICLES } from './articles';
import { SERVICE_DETAILS } from './serviceDetails';
import type { Article, CaseStudy, Experience, FaqItem, Social, Post, Project, Review, Service, ServiceDetail } from './types';

const API = (import.meta.env.VITE_ADMIN_API_URL as string | undefined)?.replace(/\/$/, '');
const KEY = import.meta.env.VITE_SITE_KEY as string | undefined;

export const isConnected = Boolean(API && KEY);

/** Colour theme chosen in the CMS (Site settings → Color theme). dark/light are the accent for each mode, deep is for gradients. */
interface Theme { key: string; dark: string; light: string; deep: string }

const THEME_CACHE = 'cms-site-theme';
const isHex = (v: unknown): v is string => typeof v === 'string' && /^#[0-9a-f]{6}$/i.test(v);

/** Sets the website's brand colours from the CMS theme. Kept in this browser too, so it still applies if the CMS can't be reached. */
function applyTheme(theme: Theme | undefined | null) {
  if (!theme || !isHex(theme.dark) || !isHex(theme.light) || !isHex(theme.deep)) return;
  const { dark, light, deep } = theme;
  let el = document.getElementById('cms-theme') as HTMLStyleElement | null;
  if (!el) { el = document.createElement('style'); el.id = 'cms-theme'; document.head.appendChild(el); }
  el.textContent =
    `html:root{--brand:${dark};--success:${dark};--brand-subtle:color-mix(in srgb,${dark} 14%,#0A0A0A);` +
    `--brand-border:color-mix(in srgb,${dark} 25%,transparent);--brand-a:${dark};--brand-b:${deep}}` +
    `html:root[data-theme="light"]{--brand:${light};--success:${light};--brand-subtle:color-mix(in srgb,${light} 12%,#FFFFFF);` +
    `--brand-border:color-mix(in srgb,${light} 25%,transparent)}`;
  try { localStorage.setItem(THEME_CACHE, JSON.stringify(theme)); } catch { /* private mode */ }
}

// Use the last known theme straight away (the fresh one replaces it once the CMS answers).
if (isConnected) {
  try { applyTheme(JSON.parse(localStorage.getItem(THEME_CACHE) ?? 'null')); } catch { /* ignore */ }
}

interface LivePayload {
  theme?: Theme;
  settings: Record<string, string>;
  contactEmail?: string;
  tools: string[];
  /** The same tools with the logo uploaded in the dashboard (img is a full URL). */
  toolItems?: { name: string; img?: string }[];
  experience?: Experience[];
  socials?: Social[];
  projects: Project[];
  services: Service[];
  reviews: Review[];
  faq: FaqItem[];
  posts: Post[];
  cases: Record<string, CaseStudy>;
  articles: Record<string, Article>;
  serviceDetails: Record<string, ServiceDetail>;
}

const settings: Record<string, string> = {};

/** A text or link managed under Site Settings in the dashboard, with the built-in value as fallback. */
export const site = (key: string, fallback: string): string => settings[key]?.trim() || fallback;

const toolLogos: Record<string, string> = {};

/** The logo uploaded for a tool in the dashboard (matched by name, ignoring case), or undefined. */
export const toolLogo = (name: string): string | undefined => toolLogos[name.trim().toLowerCase()];

function replaceArray<T>(target: T[], next: T[] | undefined) {
  if (Array.isArray(next)) target.splice(0, target.length, ...next);
}
function replaceRecord<T>(target: Record<string, T>, next: Record<string, T> | undefined) {
  if (!next) return;
  for (const k of Object.keys(target)) delete target[k];
  Object.assign(target, next);
}

/** Loads published content. Resolves either way; on failure the built-in content stays. */
export async function loadLiveContent(timeoutMs = 3500): Promise<void> {
  if (!isConnected) return;
  const ctrl = new AbortController();
  const timer = setTimeout(() => ctrl.abort(), timeoutMs);
  try {
    const res = await fetch(`${API}/api/v1/content?key=${encodeURIComponent(KEY!)}`, { signal: ctrl.signal });
    if (!res.ok) throw new Error(`Content API ${res.status}`);
    const data = (await res.json()) as LivePayload;
    applyTheme(data.theme);
    replaceArray(PROJECTS, data.projects);
    replaceArray(SERVICES, data.services);
    replaceArray(REVIEWS, data.reviews);
    replaceArray(FAQ, data.faq);
    replaceArray(POSTS, data.posts);
    replaceArray(TOOLS, data.tools);
    replaceArray(EXPERIENCE, data.experience);
    replaceArray(SOCIALS, data.socials);
    for (const t of data.toolItems ?? []) if (t.img) toolLogos[t.name.trim().toLowerCase()] = t.img;
    replaceRecord(CASES, data.cases);
    replaceRecord(ARTICLES, data.articles);
    replaceRecord(SERVICE_DETAILS, data.serviceDetails);
    Object.assign(settings, data.settings ?? {});
    if (data.contactEmail) setContactEmail(data.contactEmail);
  } catch (err) {
    console.warn('[portfolio] Using built-in content:', err);
  } finally {
    clearTimeout(timer);
  }
}

export interface ContactForm {
  name: string;
  email: string;
  service?: string;
  message: string;
  gotcha?: string;
}

/**
 * Sends the contact form to the dashboard. Returns "sent" or "error".
 * When the dashboard isn't configured it opens the visitor's email app instead ("mailto").
 */
export async function submitContact(form: ContactForm): Promise<'sent' | 'error' | 'mailto'> {
  if (!isConnected) {
    const subject = 'New project: ' + (form.service ?? '');
    const body = `Name: ${form.name}\nEmail: ${form.email}\nService: ${form.service ?? ''}\n\n${form.message}`;
    window.location.href = `mailto:${CONTACT_EMAIL}?subject=${encodeURIComponent(subject)}&body=${encodeURIComponent(body)}`;
    return 'mailto';
  }
  try {
    const res = await fetch(`${API}/api/v1/submissions`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json', 'X-Site-Key': KEY! },
      body: JSON.stringify({
        name: form.name, email: form.email, inquiryType: form.service, subject: form.service ? `New project: ${form.service}` : undefined,
        message: form.message, gotcha: form.gotcha, pageUrl: window.location.href,
      }),
    });
    return res.ok ? 'sent' : 'error';
  } catch {
    return 'error';
  }
}
