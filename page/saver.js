// Runs inside the ASTRA XI page before its own code. The page itself is left unchanged:
// this hides its controls, caps the frame rate and starts its cinematic tour.
(() => {
  'use strict';
  // Full detail kept an RTX 5070 laptop at about 113 W; these two bring the heaviest shot to about 83 W.
  const QUALITY = '.65';    // '.65', '1' (the screen's own resolution), '1.4' or '0' (automatic)
  const FRAME_CAP = '30';   // '30', '60', '90' or '0' (the screen's own rate)
  const FADE_MS = 2500;

  document.addEventListener('DOMContentLoaded', () => {
    const style = document.createElement('style');
    style.textContent =
      '*{cursor:none!important}' +
      'html,body{background:#000!important}' +
      '#ui,#toast,#warming,#loading{display:none!important}' +
      '#saverShade{position:fixed;inset:0;background:#000;z-index:99;transition:opacity ' + FADE_MS + 'ms ease-in-out}';
    document.head.append(style);

    const shade = document.createElement('div');
    shade.id = 'saverShade';
    document.body.append(shade);

    // The page removes #loading once its first frame is drawn.
    const ready = setInterval(() => {
      if (document.getElementById('loading')) return;
      clearInterval(ready);
      document.getElementById('cap').value = FRAME_CAP;
      const quality = document.getElementById('quality');
      quality.value = QUALITY;
      quality.dispatchEvent(new Event('change'));
      document.getElementById('tour').click();
      shade.style.opacity = '0';
      setTimeout(() => shade.remove(), FADE_MS + 200);
    }, 100);
  });
})();
