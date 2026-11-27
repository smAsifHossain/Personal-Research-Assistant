(() => {
  "use strict";

  const demoEmail = "demo@researchatlas.app";
  const demoPassword = "ResearchDemo!";

  const samplePapers = [
    {
      id: 1,
      code: "MM",
      title: "Explainable Multimodal Learning for Medical Imaging",
      author: "Research Atlas Sample Lab",
      year: 2025,
      pages: 142,
      topic: "Medical AI",
      progress: 100,
      added: 12,
      keywords: ["multimodal", "explainability", "clinical", "imaging", "calibration"],
      summary: "This synthetic study explores how image, report, and tabular signals could be combined while retaining explanations that clinicians can inspect.",
      method: "A fictional benchmark compares late-fusion and attention-based architectures across three simulated imaging tasks.",
      finding: "The illustrative results favor calibrated fusion models when explanations are evaluated alongside predictive accuracy."
    },
    {
      id: 2,
      code: "FE",
      title: "Federated Anomaly Detection at the Network Edge",
      author: "Research Atlas Sample Lab",
      year: 2024,
      pages: 118,
      topic: "Cybersecurity",
      progress: 100,
      added: 11,
      keywords: ["federated learning", "anomaly detection", "edge", "privacy", "drift"],
      summary: "A fabricated systems paper examining privacy-aware collaboration between edge devices that cannot share their raw traffic traces.",
      method: "Simulated clients train compact anomaly detectors under non-identical traffic distributions and intermittent connectivity.",
      finding: "Adaptive client weighting appears more stable than uniform aggregation in the synthetic drift scenarios."
    },
    {
      id: 3,
      code: "RG",
      title: "Reliable Retrieval-Augmented Generation for Scholarly Work",
      author: "Research Atlas Sample Lab",
      year: 2026,
      pages: 164,
      topic: "AI Systems",
      progress: 84,
      added: 10,
      keywords: ["retrieval", "grounding", "citations", "evaluation", "language models"],
      summary: "A synthetic evaluation framework for literature assistants, centered on retrieval quality, citation grounding, and explicit failure detection.",
      method: "The fictional protocol separates retrieval recall, evidence attribution, answer coverage, and abstention into auditable measures.",
      finding: "Pipeline-level evaluation reveals failures that a single answer-quality score would hide."
    },
    {
      id: 4,
      code: "DA",
      title: "Domain Adaptation for Post-Disaster Building Assessment",
      author: "Research Atlas Sample Lab",
      year: 2025,
      pages: 176,
      topic: "Computer Vision",
      progress: 71,
      added: 9,
      keywords: ["domain adaptation", "damage", "satellite", "segmentation", "uncertainty"],
      summary: "This fabricated paper studies how visual damage models might transfer between regions, sensors, and disaster types with limited new labels.",
      method: "A synthetic ablation compares style transfer, feature alignment, and uncertainty-filtered pseudo-labeling.",
      finding: "Combining uncertainty filtering with moderate feature alignment produces the most consistent illustrative transfer."
    },
    {
      id: 5,
      code: "EV",
      title: "Energy-Aware Motion Planning for Electric Vehicles",
      author: "Research Atlas Sample Lab",
      year: 2023,
      pages: 132,
      topic: "Autonomous Systems",
      progress: 100,
      added: 8,
      keywords: ["electric vehicles", "motion planning", "energy", "optimization", "charging"],
      summary: "A synthetic control study that balances travel time, safety margins, and energy use for electric vehicles on mixed urban routes.",
      method: "A model-predictive controller is evaluated on fictional routes with traffic, grade, and charging constraints.",
      finding: "Planning with route-level energy estimates reduces simulated consumption without materially increasing trip time."
    },
    {
      id: 6,
      code: "WS",
      title: "Privacy-Preserving Wi-Fi Sensing in Shared Spaces",
      author: "Research Atlas Sample Lab",
      year: 2024,
      pages: 109,
      topic: "Cybersecurity",
      progress: 38,
      added: 7,
      keywords: ["wifi sensing", "privacy", "representation", "occupancy", "adversarial"],
      summary: "A fictional investigation of useful occupancy sensing while reducing the ability to infer sensitive fine-grained behavior.",
      method: "Synthetic channel measurements are transformed through constrained representations and tested against utility and privacy probes.",
      finding: "The demo results illustrate a measurable tradeoff between activity detail and privacy leakage."
    },
    {
      id: 7,
      code: "SL",
      title: "Benchmarking Small Language Models for Literature Screening",
      author: "Research Atlas Sample Lab",
      year: 2026,
      pages: 151,
      topic: "AI Systems",
      progress: 62,
      added: 6,
      keywords: ["language models", "screening", "systematic review", "efficiency", "evaluation"],
      summary: "A synthetic benchmark asks whether compact language models can assist title-and-abstract screening without obscuring uncertainty.",
      method: "Fictional models are compared on recall, calibration, latency, and the amount of reviewer effort saved.",
      finding: "High recall is achievable in the illustrative data, but threshold selection remains sensitive to topic shift."
    },
    {
      id: 8,
      code: "SP",
      title: "Self-Supervised Speech Learning in Low-Resource Settings",
      author: "Research Atlas Sample Lab",
      year: 2023,
      pages: 187,
      topic: "Speech & Audio",
      progress: 100,
      added: 5,
      keywords: ["self-supervised", "speech", "low-resource", "robustness", "representation"],
      summary: "This fabricated study considers representation learning when labeled speech is scarce and recording conditions vary widely.",
      method: "A synthetic corpus is used to compare masking strategies, augmentation policies, and compact encoders.",
      finding: "Diverse pretraining conditions improve the illustrative robustness more than simply increasing model size."
    },
    {
      id: 9,
      code: "AC",
      title: "Safety-Constrained Adaptive Cruise Control",
      author: "Research Atlas Sample Lab",
      year: 2022,
      pages: 126,
      topic: "Autonomous Systems",
      progress: 100,
      added: 4,
      keywords: ["adaptive cruise", "safety", "control", "uncertainty", "traffic"],
      summary: "A fictional control paper that places interpretable safety constraints around a learning-based adaptive cruise policy.",
      method: "The demo protocol tests a constrained controller in simulated cut-in, braking, and sensor-noise scenarios.",
      finding: "Explicit safety constraints prevent the most severe synthetic failures while preserving comfortable behavior."
    },
    {
      id: 10,
      code: "CF",
      title: "Causal Feature Selection in Clinical Risk Models",
      author: "Research Atlas Sample Lab",
      year: 2025,
      pages: 139,
      topic: "Medical AI",
      progress: 24,
      added: 3,
      keywords: ["causal inference", "feature selection", "clinical", "generalization", "bias"],
      summary: "A synthetic comparison of predictive and causal feature selection when clinical environments change between training and deployment.",
      method: "Fictional patient cohorts are generated with controlled shifts in measurement and treatment policy.",
      finding: "Causally stable features generalize better in the strongest simulated shifts, though they sacrifice some in-domain fit."
    },
    {
      id: 11,
      code: "PD",
      title: "Robust Phishing Detection under Distribution Shift",
      author: "Research Atlas Sample Lab",
      year: 2024,
      pages: 116,
      topic: "Cybersecurity",
      progress: 0,
      added: 2,
      keywords: ["phishing", "distribution shift", "robustness", "email", "classification"],
      summary: "A fabricated security study focused on phishing classifiers that encounter new campaigns, vocabulary, and delivery patterns.",
      method: "Synthetic chronological splits compare static classifiers with drift monitoring and selective retraining.",
      finding: "Monitoring confidence and representation drift gives earlier warning than aggregate accuracy alone."
    },
    {
      id: 12,
      code: "ES",
      title: "Human-in-the-Loop Evidence Synthesis",
      author: "Research Atlas Sample Lab",
      year: 2026,
      pages: 186,
      topic: "Research Methods",
      progress: 46,
      added: 1,
      keywords: ["evidence synthesis", "human review", "provenance", "workflow", "automation"],
      summary: "A synthetic workflow paper about combining automation with explicit human review checkpoints in evidence synthesis.",
      method: "The fictional study maps screening, extraction, reconciliation, and provenance capture into a reviewable process.",
      finding: "Automation is most useful in the demo when uncertainty is visible and every accepted claim retains provenance."
    }
  ];

  let papers = samplePapers.map((paper) => ({ ...paper, keywords: [...paper.keywords] }));
  let toastTimer;

  const loginView = document.querySelector("#login-view");
  const appView = document.querySelector("#app-view");
  const loginForm = document.querySelector("#login-form");
  const loginError = document.querySelector("#login-error");
  const searchInput = document.querySelector("#paper-search");
  const topicFilter = document.querySelector("#topic-filter");
  const sortSelect = document.querySelector("#paper-sort");
  const tableBody = document.querySelector("#paper-table-body");
  const emptyState = document.querySelector("#empty-state");
  const resultCount = document.querySelector("#result-count");
  const sidebar = document.querySelector("#sidebar");
  const menuButton = document.querySelector("#menu-button");
  const fileInput = document.querySelector("#demo-file");

  function escapeHtml(value) {
    return String(value)
      .replaceAll("&", "&amp;")
      .replaceAll("<", "&lt;")
      .replaceAll(">", "&gt;")
      .replaceAll('"', "&quot;")
      .replaceAll("'", "&#039;");
  }

  function setSignedIn(signedIn) {
    loginView.hidden = signedIn;
    appView.hidden = !signedIn;
    try {
      if (signedIn) sessionStorage.setItem("research-atlas-demo", "open");
      else sessionStorage.removeItem("research-atlas-demo");
    } catch { /* Storage can be unavailable in strict browsing modes. */ }
    if (signedIn) {
      renderAll();
      document.querySelector("#main-content")?.focus({ preventScroll: true });
    }
  }

  function showToast(message) {
    const toast = document.querySelector("#toast");
    document.querySelector("#toast-message").textContent = message;
    toast.hidden = false;
    window.clearTimeout(toastTimer);
    toastTimer = window.setTimeout(() => { toast.hidden = true; }, 4200);
  }

  function renderAll() {
    populateTopics();
    renderStats();
    renderConcepts();
    renderLibrary();
    renderInsights();
  }

  function populateTopics() {
    const selected = topicFilter.value || "all";
    const topics = [...new Set(papers.map((paper) => paper.topic))].sort();
    topicFilter.innerHTML = '<option value="all">All topics</option>' + topics.map((topic) => `<option value="${escapeHtml(topic)}">${escapeHtml(topic)}</option>`).join("");
    topicFilter.value = topics.includes(selected) ? selected : "all";
  }

  function renderStats() {
    const totalPages = papers.reduce((sum, paper) => sum + (Number(paper.pages) || 0), 0);
    const reviewed = papers.filter((paper) => paper.progress === 100).length;
    const active = papers.filter((paper) => paper.progress > 0 && paper.progress < 100).length;
    const topicCount = new Set(papers.map((paper) => paper.topic)).size;
    const stats = [
      ["Papers in library", papers.length, "Synthetic records ready to explore", true],
      ["Fully reviewed", reviewed, `${active} currently in progress`, false],
      ["Pages represented", totalPages.toLocaleString(), "Across the sample collection", false],
      ["Research areas", topicCount, "A deliberately varied demo set", false]
    ];
    document.querySelector("#stat-grid").innerHTML = stats.map(([label, value, note, primary]) => `
      <article class="stat-card${primary ? " stat-primary" : ""}">
        <small>${escapeHtml(label)}</small><strong>${escapeHtml(value)}</strong><p>${escapeHtml(note)}</p>
      </article>`).join("");
  }

  function conceptCounts() {
    const counts = new Map();
    papers.forEach((paper) => paper.keywords.forEach((keyword) => counts.set(keyword, (counts.get(keyword) || 0) + 1)));
    return [...counts.entries()].sort((a, b) => b[1] - a[1] || a[0].localeCompare(b[0]));
  }

  function renderConcepts() {
    const top = conceptCounts().slice(0, 4);
    const max = Math.max(...top.map(([, count]) => count), 1);
    document.querySelector("#concept-list").innerHTML = top.map(([keyword, count]) => `
      <div class="concept-row"><span>${escapeHtml(keyword)}</span><b>${count} papers</b><div class="concept-line"><i style="width:${Math.round((count / max) * 100)}%"></i></div></div>
    `).join("");
  }

  function filteredPapers() {
    const query = searchInput.value.trim().toLocaleLowerCase();
    const topic = topicFilter.value;
    const filtered = papers.filter((paper) => {
      const haystack = [paper.title, paper.author, paper.topic, paper.summary, ...paper.keywords].join(" ").toLocaleLowerCase();
      return (!query || haystack.includes(query)) && (topic === "all" || paper.topic === topic);
    });
    return filtered.sort((a, b) => {
      if (sortSelect.value === "title") return a.title.localeCompare(b.title);
      if (sortSelect.value === "progress") return b.progress - a.progress || a.title.localeCompare(b.title);
      return b.added - a.added;
    });
  }

  function renderLibrary() {
    const visible = filteredPapers();
    resultCount.textContent = `${visible.length} of ${papers.length} papers`;
    emptyState.hidden = visible.length !== 0;
    tableBody.innerHTML = visible.map((paper, index) => `
      <tr>
        <td><div class="paper-title-cell"><span class="paper-code tone-${index % 4}">${escapeHtml(paper.code)}</span><div><strong title="${escapeHtml(paper.title)}">${escapeHtml(paper.title)}</strong><small>${escapeHtml(paper.author)} · ${escapeHtml(paper.pages)} pages</small></div></div></td>
        <td><span class="table-topic">${escapeHtml(paper.topic)}</span></td>
        <td><span class="table-year">${escapeHtml(paper.year)}</span></td>
        <td><div class="table-progress"><span><i style="width:${paper.progress}%"></i></span><small>${paper.progress}%</small></div></td>
        <td><button class="analyze-button" type="button" data-paper-id="${paper.id}">Analyze</button></td>
      </tr>`).join("");
  }

  function renderInsights() {
    const topicCounts = [...papers.reduce((map, paper) => map.set(paper.topic, (map.get(paper.topic) || 0) + 1), new Map()).entries()].sort((a, b) => b[1] - a[1]);
    const maxTopic = Math.max(...topicCounts.map(([, count]) => count), 1);
    document.querySelector("#topic-bars").innerHTML = topicCounts.map(([topic, count]) => `
      <div class="topic-bar"><span>${escapeHtml(topic)}</span><div><i style="width:${Math.round((count / maxTopic) * 100)}%"></i></div><b>${count}</b></div>
    `).join("");

    const reviewed = papers.filter((paper) => paper.progress === 100).length;
    const reading = papers.filter((paper) => paper.progress > 0 && paper.progress < 100).length;
    const queued = papers.filter((paper) => paper.progress === 0).length;
    const total = Math.max(papers.length, 1);
    const reviewedEnd = Math.round((reviewed / total) * 100);
    const readingEnd = reviewedEnd + Math.round((reading / total) * 100);
    document.querySelector("#reading-donut").style.background = `conic-gradient(var(--forest-2) 0 ${reviewedEnd}%, var(--gold) ${reviewedEnd}% ${readingEnd}%, #dce4dd ${readingEnd}% 100%)`;
    document.querySelector("#reviewed-count").textContent = reviewed;
    document.querySelector("#status-legend").innerHTML = `
      <li><span class="legend-swatch"></span><span>Reviewed</span><strong>${reviewed}</strong></li>
      <li><span class="legend-swatch gold"></span><span>In progress</span><strong>${reading}</strong></li>
      <li><span class="legend-swatch gray"></span><span>Queued</span><strong>${queued}</strong></li>`;

    document.querySelector("#keyword-cloud").innerHTML = conceptCounts().slice(0, 18).map(([keyword, count]) => `<span>${escapeHtml(keyword)} · ${count}</span>`).join("");
  }

  function openPaper(id) {
    const paper = papers.find((item) => item.id === Number(id));
    if (!paper) return;
    document.querySelector("#paper-dialog-title").textContent = paper.title;
    document.querySelector("#paper-meta").innerHTML = `<span><strong>Author:</strong> ${escapeHtml(paper.author)}</span><span><strong>Year:</strong> ${escapeHtml(paper.year)}</span><span><strong>Topic:</strong> ${escapeHtml(paper.topic)}</span><span><strong>Length:</strong> ${escapeHtml(paper.pages)} pages</span>`;
    document.querySelector("#paper-summary").textContent = paper.summary;
    document.querySelector("#paper-method").textContent = paper.method;
    document.querySelector("#paper-finding").textContent = paper.finding;
    document.querySelector("#paper-keywords").innerHTML = paper.keywords.map((keyword) => `<span>${escapeHtml(keyword)}</span>`).join("");
    openDialog(document.querySelector("#paper-dialog"));
  }

  function switchView(viewName) {
    const validView = ["library", "insights", "guide"].includes(viewName) ? viewName : "library";
    document.querySelectorAll("[data-panel]").forEach((panel) => {
      const visible = panel.dataset.panel === validView;
      panel.hidden = !visible;
      panel.classList.toggle("is-visible", visible);
    });
    document.querySelectorAll(".side-link[data-view]").forEach((button) => button.classList.toggle("is-active", button.dataset.view === validView));
    document.querySelector("#current-section").textContent = { library: "My library", insights: "Library insights", guide: "How the demo works" }[validView];
    closeSidebar();
    window.scrollTo({ top: 0, behavior: "smooth" });
  }

  function openDialog(dialog) {
    if (!dialog) return;
    dialog.showModal();
    document.body.classList.add("modal-open");
  }

  function closeDialog(dialog) {
    if (!dialog?.open) return;
    dialog.close();
    document.body.classList.remove("modal-open");
  }

  function closeSidebar() {
    sidebar.classList.remove("is-open");
    menuButton.setAttribute("aria-expanded", "false");
  }

  loginForm.addEventListener("submit", (event) => {
    event.preventDefault();
    const email = document.querySelector("#email").value.trim().toLocaleLowerCase();
    const password = document.querySelector("#password").value;
    if (email !== demoEmail || password !== demoPassword) {
      loginError.textContent = "Use the public demo credentials shown above.";
      return;
    }
    loginError.textContent = "";
    setSignedIn(true);
  });

  document.querySelector("#password-toggle").addEventListener("click", (event) => {
    const input = document.querySelector("#password");
    const show = input.type === "password";
    input.type = show ? "text" : "password";
    event.currentTarget.textContent = show ? "Hide" : "Show";
    event.currentTarget.setAttribute("aria-label", show ? "Hide password" : "Show password");
  });

  document.querySelectorAll("[data-copy]").forEach((button) => {
    button.addEventListener("click", async () => {
      try {
        await navigator.clipboard.writeText(button.dataset.copy);
        showToast("Copied to clipboard.");
      } catch {
        showToast("Copy is unavailable here; select the text manually.");
      }
    });
  });

  document.addEventListener("click", (event) => {
    const paperButton = event.target.closest("[data-paper-id]");
    if (paperButton) openPaper(paperButton.dataset.paperId);

    const viewButton = event.target.closest("[data-view]");
    if (viewButton) switchView(viewButton.dataset.view);

    const openButton = event.target.closest("[data-open-dialog]");
    if (openButton) openDialog(document.getElementById(openButton.dataset.openDialog));

    const closeButton = event.target.closest("[data-close-dialog]");
    if (closeButton) closeDialog(closeButton.closest("dialog"));
  });

  document.querySelectorAll("dialog").forEach((dialog) => {
    dialog.addEventListener("click", (event) => {
      if (event.target === dialog) closeDialog(dialog);
    });
    dialog.addEventListener("close", () => document.body.classList.remove("modal-open"));
  });

  [searchInput, topicFilter, sortSelect].forEach((control) => control.addEventListener(control === searchInput ? "input" : "change", renderLibrary));

  menuButton.addEventListener("click", () => {
    const open = sidebar.classList.toggle("is-open");
    menuButton.setAttribute("aria-expanded", String(open));
  });
  document.querySelector("#sidebar-scrim").addEventListener("click", closeSidebar);

  document.querySelector("#logout-button").addEventListener("click", () => {
    setSignedIn(false);
    if (/\/demo\/?$/i.test(window.location.pathname)) {
      window.location.assign("/Account/Login");
      return;
    }
    switchView("library");
    window.scrollTo({ top: 0, behavior: "auto" });
  });

  document.querySelector("#reset-button").addEventListener("click", () => {
    papers = samplePapers.map((paper) => ({ ...paper, keywords: [...paper.keywords] }));
    searchInput.value = "";
    topicFilter.value = "all";
    sortSelect.value = "recent";
    renderAll();
    switchView("library");
    showToast("The sample workspace was reset.");
  });

  fileInput.addEventListener("change", () => {
    document.querySelector("#file-label").textContent = fileInput.files?.[0]?.name || "Choose a PDF";
    document.querySelector("#upload-error").textContent = "";
  });

  document.querySelector("#upload-form").addEventListener("submit", (event) => {
    event.preventDefault();
    const file = fileInput.files?.[0];
    if (!file || !file.name.toLocaleLowerCase().endsWith(".pdf")) {
      document.querySelector("#upload-error").textContent = "Choose a PDF file for this browser-only interaction.";
      return;
    }
    const title = file.name.replace(/\.pdf$/i, "").replaceAll(/[_-]+/g, " ").trim() || "Untitled demo paper";
    const nextId = Math.max(...papers.map((paper) => paper.id), 0) + 1;
    papers.unshift({
      id: nextId,
      code: "NEW",
      title,
      author: "Browser-only demo entry",
      year: new Date().getFullYear(),
      pages: "—",
      topic: "Session upload",
      progress: 0,
      added: Math.max(...papers.map((paper) => paper.added), 0) + 1,
      keywords: ["local demo", "not analyzed"],
      summary: "This filename was added only to the current browser tab. The selected file was not uploaded, read, or stored.",
      method: "No analysis runs in the static demo. The full ASP.NET application contains the local PDF-processing workflow.",
      finding: "This interaction demonstrates how a new library item would appear without claiming that the file was processed."
    });
    fileInput.value = "";
    document.querySelector("#file-label").textContent = "Choose a PDF";
    closeDialog(document.querySelector("#upload-dialog"));
    renderAll();
    switchView("library");
    showToast("Added to this tab only. No file data was uploaded.");
  });

  document.querySelector("#toast-close").addEventListener("click", () => {
    window.clearTimeout(toastTimer);
    document.querySelector("#toast").hidden = true;
  });

  const query = new URLSearchParams(window.location.search);
  const openedFromMainLogin = query.get("session") === "demo";
  if (openedFromMainLogin) {
    window.history.replaceState({}, document.title, window.location.pathname);
  }

  let resumeDemo = openedFromMainLogin;
  try { resumeDemo = sessionStorage.getItem("research-atlas-demo") === "open"; } catch { /* Ignore blocked storage. */ }
  if (openedFromMainLogin) resumeDemo = true;
  setSignedIn(resumeDemo);
})();
