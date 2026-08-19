import * as THREE from "three";

function fabric(color, opts = {}) {
  return new THREE.MeshStandardMaterial({
    color,
    roughness: opts.roughness ?? 0.72,
    metalness: opts.metalness ?? 0.08,
    side: THREE.DoubleSide,
    transparent: Boolean(opts.opacity && opts.opacity < 1),
    opacity: opts.opacity ?? 1,
    emissive: opts.emissive ?? 0x000000,
    emissiveIntensity: opts.emissiveIntensity ?? 0
  });
}

function pole(height = 3.2) {
  const mesh = new THREE.Mesh(
    new THREE.CylinderGeometry(0.05, 0.06, height, 8),
    new THREE.MeshStandardMaterial({ color: 0x5a4632, roughness: 0.6, metalness: 0.2 })
  );
  mesh.castShadow = true;
  return mesh;
}

export function createTent(style = "royal", colorHex = "#e8c872") {
  const group = new THREE.Group();
  const color = new THREE.Color(colorHex);
  const cloth = fabric(color);
  const trim = fabric(0xd4af37, { metalness: 0.55, roughness: 0.28 });

  if (style === "dome") {
    const dome = new THREE.Mesh(new THREE.IcosahedronGeometry(1.7, 2), fabric(color, { opacity: 0.88, roughness: 0.35 }));
    dome.position.y = 1.7;
    const frame = new THREE.Mesh(
      new THREE.IcosahedronGeometry(1.72, 1),
      new THREE.MeshBasicMaterial({ color: 0xf2e6c4, wireframe: true, transparent: true, opacity: 0.35 })
    );
    frame.position.copy(dome.position);
    group.add(dome, frame);
  } else if (style === "bedouin") {
    const wall = new THREE.Mesh(new THREE.CylinderGeometry(2.1, 2.25, 1.6, 10, 1, true), cloth);
    wall.position.y = 0.8;
    const roof = new THREE.Mesh(new THREE.ConeGeometry(2.35, 1.8, 10), cloth);
    roof.position.y = 2.5;
    const inner = new THREE.Mesh(new THREE.CircleGeometry(2.05, 20), fabric(0x4a1c14));
    inner.rotation.x = -Math.PI / 2;
    inner.position.y = 0.04;
    const p = pole(3.8);
    p.position.y = 1.9;
    group.add(wall, roof, inner, p);
  } else if (style === "pagoda") {
    const base = new THREE.Mesh(new THREE.BoxGeometry(3.2, 1.8, 3.2), cloth);
    base.position.y = 0.9;
    const roof = new THREE.Mesh(new THREE.ConeGeometry(2.7, 1.4, 4), trim);
    roof.position.y = 2.5;
    roof.rotation.y = Math.PI / 4;
    group.add(base, roof);
  } else {
    const w = style === "marquee" ? 4.6 : 3.4;
    const d = style === "marquee" ? 2.6 : 2.8;
    const wall = new THREE.Mesh(new THREE.BoxGeometry(w, 1.7, d), cloth);
    wall.position.y = 0.85;
    const roof = new THREE.Mesh(new THREE.ConeGeometry(Math.max(w, d) * 0.72, 1.5, 4), cloth);
    roof.rotation.y = Math.PI / 4;
    roof.position.y = 2.45;
    const peak = new THREE.Mesh(new THREE.SphereGeometry(0.12, 10, 10), trim);
    peak.position.y = 3.25;
    [-1, 1].forEach((x) => {
      [-1, 1].forEach((z) => {
        const p = pole(2.2);
        p.position.set((w / 2 - 0.15) * x, 1.1, (d / 2 - 0.15) * z);
        group.add(p);
      });
    });
    const glow = new THREE.PointLight(0xffd79a, 1.4, 8);
    glow.position.set(0, 1.4, 0);
    group.add(wall, roof, peak, glow);
  }

  group.traverse((obj) => {
    if (obj.isMesh) {
      obj.castShadow = true;
      obj.receiveShadow = true;
    }
  });
  return group;
}

export function mountTentViewer(canvas, options = {}) {
  if (!canvas) return;
  const scene = new THREE.Scene();
  scene.background = new THREE.Color(0x140e10);
  scene.fog = new THREE.Fog(0x140e10, 8, 22);

  const camera = new THREE.PerspectiveCamera(42, 1, 0.1, 80);
  camera.position.set(5.2, 3.4, 6.2);

  const renderer = new THREE.WebGLRenderer({ canvas, antialias: true, alpha: true });
  renderer.setPixelRatio(Math.min(window.devicePixelRatio, 2));
  renderer.shadowMap.enabled = true;

  scene.add(new THREE.HemisphereLight(0xfff1d6, 0x2a1a12, 1.1));
  const sun = new THREE.DirectionalLight(0xffe6b0, 1.4);
  sun.position.set(4, 8, 3);
  sun.castShadow = true;
  scene.add(sun);

  const ground = new THREE.Mesh(
    new THREE.CircleGeometry(8, 40),
    new THREE.MeshStandardMaterial({ color: 0x3a2a1c, roughness: 1 })
  );
  ground.rotation.x = -Math.PI / 2;
  ground.receiveShadow = true;
  scene.add(ground);

  const tent = createTent(options.style, options.color);
  scene.add(tent);

  const resize = () => {
    const w = canvas.clientWidth || canvas.parentElement.clientWidth || 640;
    const h = canvas.clientHeight || 460;
    camera.aspect = w / h;
    camera.updateProjectionMatrix();
    renderer.setSize(w, h, false);
  };
  resize();
  window.addEventListener("resize", resize);

  let dragging = false;
  let lastX = 0;
  canvas.addEventListener("pointerdown", (e) => {
    dragging = true;
    lastX = e.clientX;
    canvas.setPointerCapture(e.pointerId);
  });
  canvas.addEventListener("pointerup", () => { dragging = false; });
  canvas.addEventListener("pointermove", (e) => {
    if (!dragging) return;
    tent.rotation.y += (e.clientX - lastX) * 0.01;
    lastX = e.clientX;
  });

  const tick = () => {
    if (!dragging) tent.rotation.y += 0.004;
    renderer.render(scene, camera);
    requestAnimationFrame(tick);
  };
  tick();
}
