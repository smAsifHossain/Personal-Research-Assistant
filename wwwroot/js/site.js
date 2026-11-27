(() => {
  "use strict";

  const navToggle = document.querySelector("[data-nav-toggle]");
  const navMenu = document.querySelector("[data-nav-menu]");
  navToggle?.addEventListener("click", () => {
    const isOpen = navMenu?.classList.toggle("is-open") ?? false;
    navToggle.setAttribute("aria-expanded", String(isOpen));
  });

  document.querySelectorAll("[data-dismiss-toast]").forEach((button) => {
    button.addEventListener("click", () => dismissToast(button.closest("[data-toast]")));
  });

  document.querySelectorAll("[data-toast]").forEach((toast) => {
    window.setTimeout(() => dismissToast(toast), 6500);
  });

  function dismissToast(toast) {
    if (!toast || toast.classList.contains("is-hiding")) return;
    toast.classList.add("is-hiding");
    window.setTimeout(() => toast.remove(), 220);
  }

  document.querySelectorAll("[data-password-toggle]").forEach((button) => {
    button.addEventListener("click", () => {
      const input = button.parentElement?.querySelector("input");
      if (!input) return;
      const showing = input.type === "text";
      input.type = showing ? "password" : "text";
      button.textContent = showing ? "Show" : "Hide";
      button.setAttribute("aria-label", showing ? "Show password" : "Hide password");
    });
  });

  document.querySelectorAll("[data-fill-demo]").forEach((button) => {
    button.addEventListener("click", () => {
      const email = document.querySelector("#Email");
      const password = document.querySelector("#Password");
      if (!email || !password) return;

      email.value = "demo@researchatlas.app";
      password.value = "ResearchDemo!";
      password.type = "text";

      const toggle = document.querySelector("[data-password-toggle]");
      if (toggle) {
        toggle.textContent = "Hide";
        toggle.setAttribute("aria-label", "Hide password");
      }

      email.dispatchEvent(new Event("input", { bubbles: true }));
      password.dispatchEvent(new Event("input", { bubbles: true }));
      email.focus();
    });
  });

  const fileInput = document.querySelector("[data-file-input]");
  const fileLabel = document.querySelector("[data-file-label]");
  const dropZone = document.querySelector("[data-drop-zone]");

  function updateFileLabel(file) {
    if (fileLabel) fileLabel.textContent = file?.name || "Choose a PDF";
  }

  fileInput?.addEventListener("change", () => updateFileLabel(fileInput.files?.[0]));

  if (dropZone && fileInput) {
    ["dragenter", "dragover"].forEach((eventName) => {
      dropZone.addEventListener(eventName, (event) => {
        event.preventDefault();
        dropZone.classList.add("is-dragging");
      });
    });
    ["dragleave", "drop"].forEach((eventName) => {
      dropZone.addEventListener(eventName, (event) => {
        event.preventDefault();
        dropZone.classList.remove("is-dragging");
      });
    });
    dropZone.addEventListener("drop", (event) => {
      const file = event.dataTransfer?.files?.[0];
      if (!file) return;
      const transfer = new DataTransfer();
      transfer.items.add(file);
      fileInput.files = transfer.files;
      updateFileLabel(file);
    });
  }

  document.querySelectorAll("[data-focus-upload]").forEach((button) => {
    button.addEventListener("click", () => {
      document.querySelector("#upload-panel")?.scrollIntoView({ behavior: "smooth", block: "center" });
      window.setTimeout(() => fileInput?.click(), 350);
    });
  });

  document.querySelectorAll("[data-table-search]").forEach((input) => {
    input.addEventListener("input", () => {
      const tableId = input.dataset.tableSearch;
      const table = document.getElementById(tableId);
      if (!table) return;

      const query = input.value.trim().toLocaleLowerCase();
      let visibleRows = 0;
      table.querySelectorAll("tbody tr").forEach((row) => {
        const value = (row.dataset.searchValue || row.textContent || "").toLocaleLowerCase();
        const isVisible = !query || value.includes(query);
        row.hidden = !isVisible;
        if (isVisible) visibleRows += 1;
      });

      const emptyMessage = document.querySelector(`[data-empty-filter="${CSS.escape(tableId)}"]`);
      if (emptyMessage) emptyMessage.hidden = visibleRows !== 0;
    });
  });

  document.querySelectorAll("form[data-confirm]").forEach((form) => {
    form.addEventListener("submit", (event) => {
      if (!window.confirm(form.dataset.confirm)) event.preventDefault();
    });
  });

  document.querySelectorAll("[data-copy-target]").forEach((button) => {
    button.addEventListener("click", async () => {
      const target = document.getElementById(button.dataset.copyTarget);
      if (!target) return;
      const label = button.querySelector("[data-copy-label]");
      try {
        await navigator.clipboard.writeText(target.textContent || "");
        if (label) label.textContent = "Copied";
        window.setTimeout(() => { if (label) label.textContent = "Copy extracted text"; }, 1800);
      } catch {
        if (label) label.textContent = "Copy failed";
      }
    });
  });

  document.querySelectorAll("[data-text-search]").forEach((input) => {
    const target = document.getElementById(input.dataset.textSearch);
    const count = document.querySelector("[data-search-count]");
    input.addEventListener("input", () => {
      if (!target || !count) return;
      const query = input.value.trim();
      if (!query) {
        count.textContent = "";
        return;
      }
      const escaped = query.replace(/[.*+?^${}()|[\]\\]/g, "\\$&");
      const matches = (target.textContent || "").match(new RegExp(escaped, "gi"));
      count.textContent = `${matches?.length || 0} match${matches?.length === 1 ? "" : "es"} in the extracted text`;
    });
  });
})();
