const defaults = {
  blur: 18,
  opacity: 16,
  radius: 28,
  saturation: 150,
};

const controls = {
  blur: {
    range: document.getElementById("blurRange"),
    output: document.getElementById("blurValue"),
    unit: "px",
    css: "--glass-blur",
  },
  opacity: {
    range: document.getElementById("opacityRange"),
    output: document.getElementById("opacityValue"),
    unit: "%",
    css: "--glass-opacity",
  },
  radius: {
    range: document.getElementById("radiusRange"),
    output: document.getElementById("radiusValue"),
    unit: "px",
    css: "--glass-radius",
  },
  saturation: {
    range: document.getElementById("saturationRange"),
    output: document.getElementById("saturationValue"),
    unit: "%",
    css: "--glass-saturation",
  },
};

const compareButton = document.getElementById("compareButton");
const resetButton = document.getElementById("resetButton");
const copyButton = document.getElementById("copyButton");
const toast = document.getElementById("toast");
let toastTimer;

function updateControl(key) {
  const control = controls[key];
  const value = Number(control.range.value);

  control.output.value = `${value}${control.unit}`;

  if (key === "opacity") {
    document.documentElement.style.setProperty(control.css, value / 100);
    return;
  }

  document.documentElement.style.setProperty(control.css, `${value}${control.unit}`);
}

function resetControls() {
  Object.entries(defaults).forEach(([key, value]) => {
    controls[key].range.value = value;
    updateControl(key);
  });

  document.body.classList.remove("is-solid");
  compareButton.setAttribute("aria-pressed", "false");
  compareButton.innerHTML = '<span class="compare-dot"></span>关闭磨砂对比';
  showToast("已恢复默认磨砂参数");
}

function showToast(message) {
  window.clearTimeout(toastTimer);
  toast.textContent = message;
  toast.classList.add("is-visible");

  toastTimer = window.setTimeout(() => {
    toast.classList.remove("is-visible");
  }, 2200);
}

async function copyCurrentCss() {
  const styles = getComputedStyle(document.documentElement);
  const css = `.glass {
  background: rgba(255, 255, 255, ${styles.getPropertyValue("--glass-opacity").trim()});
  border: 1px solid rgba(255, 255, 255, 0.48);
  border-radius: ${styles.getPropertyValue("--glass-radius").trim()};
  box-shadow: 0 24px 70px rgba(31, 35, 74, 0.16),
              inset 0 1px 0 rgba(255, 255, 255, 0.42);
  backdrop-filter: blur(${styles.getPropertyValue("--glass-blur").trim()})
                   saturate(${styles.getPropertyValue("--glass-saturation").trim()});
  -webkit-backdrop-filter: blur(${styles.getPropertyValue("--glass-blur").trim()})
                           saturate(${styles.getPropertyValue("--glass-saturation").trim()});
}`;

  try {
    await navigator.clipboard.writeText(css);
    showToast("当前玻璃样式已复制");
  } catch (error) {
    const textarea = document.createElement("textarea");
    textarea.value = css;
    textarea.style.position = "fixed";
    textarea.style.opacity = "0";
    document.body.appendChild(textarea);
    textarea.select();
    document.execCommand("copy");
    textarea.remove();
    showToast("当前玻璃样式已复制");
  }
}

Object.entries(controls).forEach(([key, control]) => {
  control.range.addEventListener("input", () => updateControl(key));
  updateControl(key);
});

document.querySelectorAll(".theme-button").forEach((button) => {
  button.addEventListener("click", () => {
    document.body.dataset.theme = button.dataset.theme;

    document.querySelectorAll(".theme-button").forEach((item) => {
      item.classList.toggle("is-active", item === button);
    });
  });
});

compareButton.addEventListener("click", () => {
  const isSolid = document.body.classList.toggle("is-solid");
  compareButton.setAttribute("aria-pressed", String(isSolid));
  compareButton.innerHTML = isSolid
    ? '<span class="compare-dot"></span>恢复磨砂效果'
    : '<span class="compare-dot"></span>关闭磨砂对比';
});

resetButton.addEventListener("click", resetControls);
copyButton.addEventListener("click", copyCurrentCss);

const musicCard = document.querySelector(".music-card");
const playButton = document.querySelector(".play-button");

playButton.addEventListener("click", () => {
  const isPlaying = musicCard.classList.toggle("is-playing");
  playButton.setAttribute("aria-label", isPlaying ? "暂停" : "播放");
  playButton.innerHTML = isPlaying
    ? '<svg viewBox="0 0 24 24" fill="currentColor" aria-hidden="true"><rect x="7" y="5" width="3.5" height="14" rx="1"/><rect x="13.5" y="5" width="3.5" height="14" rx="1"/></svg>'
    : '<svg viewBox="0 0 24 24" fill="currentColor" aria-hidden="true"><path d="M8 5.8v12.4a1 1 0 0 0 1.52.85l9.3-6.2a1 1 0 0 0 0-1.7l-9.3-6.2A1 1 0 0 0 8 5.8Z"/></svg>';
});
