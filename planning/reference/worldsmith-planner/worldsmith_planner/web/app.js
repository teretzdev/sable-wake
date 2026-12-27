/* worldsmith-planner UI frontend */
const API = "http://127.0.0.1:8765";

const app = {
  images: [],
  choices: [],
  currentPlanId: null,

  init() {
    this.bindNav();
    this.bindForm();
    this.checkBackend();
    this.loadGenerators();
    this.loadPlans();
  },

  // ----- navigation -----
  bindNav() {
    document.querySelectorAll(".nav-item").forEach(el => {
      el.addEventListener("click", (e) => {
        e.preventDefault();
        const section = el.dataset.section;
        this.showSection(section);
        document.querySelectorAll(".nav-item").forEach(n => n.classList.remove("active"));
        el.classList.add("active");
      });
    });
  },

  showSection(section) {
    document.querySelectorAll(".section").forEach(s => s.classList.remove("active"));
    const el = document.getElementById("section-" + section);
    if (el) el.classList.add("active");
  },

  // ----- backend status -----
  async checkBackend() {
    try {
      const res = await fetch(`${API}/api/generators`);
      if (res.ok) {
        this.setStatus("ok", "Backend online");
      } else {
        this.setStatus("bad", "Backend error");
      }
    } catch (e) {
      this.setStatus("bad", "Backend not running");
    }
  },

  setStatus(kind, text) {
    const ind = document.getElementById("indicator");
    const txt = document.getElementById("status-text");
    ind.className = "indicator " + kind;
    txt.textContent = text;
  },

  // ----- generators -----
  async loadGenerators() {
    try {
      const res = await fetch(`${API}/api/generators`);
      const data = await res.json();
      const grid = document.getElementById("generator-grid");
      grid.innerHTML = "";
      for (const g of data.generators) {
        const card = document.createElement("div");
        card.className = "gen-card";
        card.innerHTML = `
          <h3>${escapeHtml(g.name)}</h3>
          <p>${escapeHtml(g.description)}</p>
          <div class="gen-meta">
            ${g.accepts_images ? '<span>🖼 images</span>' : ''}
            ${g.accepts_library ? '<span>📚 library</span>' : ''}
            <span>${g.output_sections.join(", ") || "default"}</span>
          </div>
          <div class="examples">
            <b>Example prompts:</b>
            <ul>
              ${g.example_prompts.map(p => `<li>${escapeHtml(p)}</li>`).join("")}
            </ul>
          </div>
        `;
        card.addEventListener("click", () => {
          // Quick-fill the goal with an example prompt
          const ta = document.getElementById("goal-input");
          ta.value = g.example_prompts[0] || "";
          this.showSection("plan");
          document.querySelector('[data-section="plan"]').classList.add("active");
          document.querySelectorAll(".nav-item").forEach(n => n.classList.remove("active"));
          document.querySelector('[data-section="plan"]').classList.add("active");
        });
        grid.appendChild(card);
      }
    } catch (e) {
      console.error("loadGenerators", e);
    }
  },

  // ----- plans list -----
  async loadPlans() {
    try {
      const res = await fetch(`${API}/api/plans`);
      const data = await res.json();
      const list = document.getElementById("plans-list");
      if (!data.plans || data.plans.length === 0) {
        list.innerHTML = '<div class="empty">No plans yet. Create one in New Plan.</div>';
        return;
      }
      list.innerHTML = "";
      for (const p of data.plans) {
        const el = document.createElement("div");
        el.className = "req-card";
        el.innerHTML = `
          <div class="req-header">
            <div class="req-gen">${escapeHtml(p.goal)}</div>
            <div class="req-meta">${p.requirements} requirements • ${new Date(p.created_at * 1000).toLocaleString()}</div>
          </div>
        `;
        el.addEventListener("click", () => this.openPlan(p.id));
        list.appendChild(el);
      }
    } catch (e) {
      console.error("loadPlans", e);
    }
  },

  async openPlan(planId) {
    try {
      const res = await fetch(`${API}/api/plan/${planId}`);
      const data = await res.json();
      this.renderResult(data.plan, data.payloads);
      this.currentPlanId = planId;
      this.showSection("result");
    } catch (e) {
      console.error("openPlan", e);
      alert("Failed to load plan.");
    }
  },

  // ----- form -----
  bindForm() {
    const form = document.getElementById("plan-form");
    form.addEventListener("submit", async (e) => {
      e.preventDefault();
      const goal = document.getElementById("goal-input").value.trim();
      if (!goal) return;
      const backend = document.getElementById("backend-select").value;

      const btn = form.querySelector('button[type="submit"]');
      const orig = btn.textContent;
      btn.textContent = "Planning…";
      btn.disabled = true;

      try {
        const res = await fetch(`${API}/api/plan`, {
          method: "POST",
          headers: { "Content-Type": "application/json" },
          body: JSON.stringify({ goal, backend, images: this.images, choices: this.choices }),
        });
        const data = await res.json();
        if (!res.ok) throw new Error(data.error || "plan failed");
        this.renderResult(data, []);
        this.currentPlanId = data.plan_id;
        this.showSection("result");
        this.loadPlans();
      } catch (err) {
        alert(err.message);
      } finally {
        btn.textContent = orig;
        btn.disabled = false;
      }
    });

    document.getElementById("add-image").addEventListener("click", () => {
      const path = prompt("Image file path (e.g. C:\\Users\\Shadow\\character.png):");
      if (!path) return;
      const purpose = prompt("Purpose (character_reference, map_sketch, item_icon…):", "reference");
      if (purpose === null) return;
      this.images.push({ path, purpose: purpose || "reference", mime: "image/png" });
      this.renderChips();
    });

    document.getElementById("add-choice").addEventListener("click", () => {
      const id = prompt("Choice id (e.g. level, tone):");
      if (!id) return;
      const label = prompt("Label (e.g. 3, spooky):", id);
      if (label === null) return;
      const value = prompt("Value:", label);
      if (value === null) return;
      this.choices.push({ id, label, value });
      this.renderChips();
    });

    // Export buttons
    document.getElementById("btn-export-json").addEventListener("click", () => {
      if (!this.currentPlanId) return;
      const out = prompt("Save plan.json to path:", "plan.json");
      if (!out) return;
      this.exportPlan(out, null);
    });
    document.getElementById("btn-export-runbook").addEventListener("click", () => {
      if (!this.currentPlanId) return;
      const out = prompt("Save plan.json to path:", "plan.json");
      if (!out) return;
      const rb = prompt("Save runbook.md to path:", "runbook.md");
      if (!rb) return;
      this.exportPlan(out, rb);
    });
  },

  renderChips() {
    const imgList = document.getElementById("images-list");
    const choiceList = document.getElementById("choices-list");
    imgList.innerHTML = "";
    choiceList.innerHTML = "";

    this.images.forEach((img, i) => {
      const tpl = document.getElementById("image-chip").cloneNode(true).content.firstElementChild;
      tpl.querySelector(".chip-name").textContent = img.path + " (" + img.purpose + ")";
      tpl.querySelector("input").name = "images-" + i;
      tpl.querySelector("input").value = JSON.stringify(img);
      tpl.querySelector(".chip-remove").addEventListener("click", () => {
        this.images.splice(i, 1);
        this.renderChips();
      });
      imgList.appendChild(tpl);
    });

    this.choices.forEach((ch, i) => {
      const tpl = document.getElementById("choice-chip").cloneNode(true).content.firstElementChild;
      tpl.querySelector(".chip-name").textContent = ch.id + " = " + ch.label;
      tpl.querySelector("input").name = "choices-" + i;
      tpl.querySelector("input").value = JSON.stringify(ch);
      tpl.querySelector(".chip-remove").addEventListener("click", () => {
        this.choices.splice(i, 1);
        this.renderChips();
      });
      choiceList.appendChild(tpl);
    });
  },

  // ----- render results -----
  renderResult(plan, payloads) {
    const summary = document.getElementById("result-summary");
    const list = document.getElementById("requirements-list");
    summary.innerHTML = `
      <div class="summary-badge"><b>Backend:</b> ${plan.backend || "?"}</div>
      <div style="font-weight:700; margin-bottom:0.5rem;">${escapeHtml(plan.goal)}</div>
      <div class="summary-badge"><b>${plan.requirements.length}</b> requirements</div>
    `;
    list.innerHTML = "";
    for (const rid of plan.order) {
      const req = plan.requirements.find(r => r.id === rid);
      if (!req) continue;
      const deps = (req.depends_on && req.depends_on.length) ? req.depends_on.join(", ") : "(none)";
      const el = document.createElement("div");
      el.className = "req-card";
      el.innerHTML = `
        <div class="req-header">
          <div class="req-gen">${escapeHtml(req.generator)}</div>
          <div class="req-meta">priority ${req.priority} • depends on ${deps}</div>
        </div>
        <p class="req-prompt">${escapeHtml(req.input_prompt)}</p>
        <div class="req-sections">
          <b>Output sections:</b> ${req.output_sections && req.output_sections.length ? req.output_sections.join(", ") : "(default)"}
          ${req.input_images && req.input_images.length ? ` • <b>Images:</b> ${req.input_images.map(i => i.path + " (" + i.purpose + ")").join(", ")}` : ""}
        </div>
      `;
      list.appendChild(el);
    }
  },

  async exportPlan(out, runbookPath) {
    try {
      const res = await fetch(`${API}/api/export`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ plan_id: this.currentPlanId, out: out, runbook: runbookPath }),
      });
      const data = await res.json();
      if (!res.ok) throw new Error(data.error || "export failed");
      let msg = "Saved " + data.plan;
      if (data.runbook) msg += " and " + data.runbook;
      alert(msg);
    } catch (err) {
      alert(err.message);
    }
  },
};

document.addEventListener("DOMContentLoaded", () => app.init());

function escapeHtml(s) {
  if (s == null) return "";
  return String(s)
    .replace(/&/g, "&amp;")
    .replace(/</g, "&lt;")
    .replace(/>/g, "&gt;")
    .replace(/"/g, "&quot;")
    .replace(/'/g, "&#039;");
}
