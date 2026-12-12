// Site-wide additions to the DocFX modern template.
//
// Versions: the site holds one folder per docs version (/0.1/, /latest/), with versions.json at the top
// listing them. DocFX draws the version dropdown from that list itself and keeps you on the same page
// when you switch; this file points it at the list, writes the current version's name on the dropdown,
// and shows a banner on any version that isn't the newest release.
//
// A single-version build (docfx docfx.json --serve) has no versions.json; then nothing here shows.

// docfx:rel is the path from this page to its version's folder, so the site root is one folder above it.
const rel = document.querySelector('meta[name="docfx:rel"]')?.getAttribute("content") ?? "./";
const versionRoot = new URL(rel, window.location.href);
const siteRoot = new URL("../", versionRoot);
const current = decodeURIComponent(versionRoot.pathname.split("/").filter(Boolean).pop() ?? "");
const versionsUrl = new URL("versions.json", siteRoot).href;

async function loadVersions() {
  try {
    const response = await fetch(versionsUrl);
    if (!response.ok) return [];
    const list = await response.json();
    return Array.isArray(list) ? list : [];
  } catch {
    return [];
  }
}

function samePageIn(version) {
  // The address of this page in another version. If that version doesn't have the page, the site's
  // 404 page sends the reader to that version's front page.
  const here = window.location.href.slice(versionRoot.href.length);
  return new URL(version + "/" + here, siteRoot).href;
}

function showBanner(versions) {
  const releases = versions.map(v => v.label).filter(l => l !== "latest");
  const newest = releases[0];
  if (!newest || current === newest || !versions.some(v => v.label === current)) return;

  const banner = document.createElement("div");
  banner.className = "version-banner";
  banner.setAttribute("role", "note");
  const text = document.createElement("span");
  text.textContent = current === "latest"
    ? `You're reading the docs for the next release of Mantra. Some of this isn't in ${newest} yet.`
    : `These are the docs for Mantra ${current}. The newest release is ${newest}.`;
  const link = document.createElement("a");
  link.href = samePageIn(newest);
  link.textContent = `Go to ${newest}`;
  banner.append(text, " ", link);
  document.body.prepend(banner);
}

function labelDropdown() {
  // DocFX draws the version dropdown as an icon only, and redraws the top bar now and then (on a theme
  // change, for one), so the label is put back whenever it goes missing.
  const navbar = document.getElementById("navbar");
  if (!navbar) return;
  const apply = () => {
    const toggle = navbar.querySelector('.icons .dropdown-toggle .bi-tag')?.parentElement;
    if (toggle && !toggle.querySelector(".version-label")) {
      const label = document.createElement("span");
      label.className = "version-label";
      label.textContent = current;
      toggle.append(label);
    }
  };
  apply();
  new MutationObserver(apply).observe(navbar, { childList: true, subtree: true });
}

export default {
  versions: versionsUrl,
  start: async () => {
    const versions = await loadVersions();
    if (versions.length === 0) return;
    showBanner(versions);
    labelDropdown();
  },
};
