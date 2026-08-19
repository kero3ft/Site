import * as THREE from "three";
import { createTent } from "./tent-viewer.js";

const canvas = document.getElementById("desert-canvas");
if (canvas) {
  const scene = new THREE.Scene();
  scene.background = new THREE.Color(0x07050c);
  scene.fog = new THREE.FogExp2(0x0c0810, 0.028);

  const camera = new THREE.PerspectiveCamera(52, 1, 0.1, 200);
  camera.position.set(10, 6.5, 14);

  const renderer = new THREE.WebGLRenderer({ canvas, antialias: true });
  renderer.setPixelRatio(Math.min(window.devicePixelRatio, 2));
  renderer.shadowMap.enabled = true;
  renderer.toneMapping = THREE.ACESFilmicToneMapping;
  renderer.toneMappingExposure = 1.05;

  scene.add(new THREE.HemisphereLight(0x9bb7ff, 0x2a160c, 0.55));
  const moon = new THREE.DirectionalLight(0xc9d7ff, 0.85);
  moon.position.set(-12, 18, 8);
  moon.castShadow = true;
  scene.add(moon);
  const fire = new THREE.PointLight(0xff9a3c, 2.2, 18);
  fire.position.set(0.6, 1.2, 2.2);
  scene.add(fire);

  const sand = new THREE.Mesh(
    new THREE.CircleGeometry(80, 70),
    new THREE.MeshStandardMaterial({ color: 0x6b4e32, roughness: 1 })
  );
  sand.rotation.x = -Math.PI / 2;
  sand.receiveShadow = true;
  scene.add(sand);

  for (let i = 0; i < 18; i++) {
    const dune = new THREE.Mesh(
      new THREE.SphereGeometry(4 + Math.random() * 5, 16, 12),
      new THREE.MeshStandardMaterial({ color: 0x7a5738, roughness: 1 })
    );
    dune.scale.y = 0.28;
    dune.position.set((Math.random() - 0.5) * 70, 0.2, (Math.random() - 0.5) * 70);
    dune.receiveShadow = true;
    scene.add(dune);
  }

  const catalog = [
    { style: "royal", color: "#e8c872", x: 0, z: 0, s: 1.15 },
    { style: "bedouin", color: "#8b1e1e", x: -7.5, z: 3.2, s: 0.95 },
    { style: "marquee", color: "#f7f1e3", x: 8.2, z: 2.4, s: 0.9 },
    { style: "dome", color: "#7eb6d9", x: -3.4, z: 7.5, s: 0.8 },
    { style: "pagoda", color: "#111111", x: 4.8, z: 7.2, s: 0.85 }
  ];
  const tents = catalog.map((item) => {
    const tent = createTent(item.style, item.color);
    tent.position.set(item.x, 0, item.z);
    tent.scale.setScalar(item.s);
    scene.add(tent);
    return tent;
  });

  const starGeo = new THREE.BufferGeometry();
  const starCount = 900;
  const positions = new Float32Array(starCount * 3);
  for (let i = 0; i < starCount; i++) {
    positions[i * 3] = (Math.random() - 0.5) * 160;
    positions[i * 3 + 1] = 18 + Math.random() * 40;
    positions[i * 3 + 2] = (Math.random() - 0.5) * 160;
  }
  starGeo.setAttribute("position", new THREE.BufferAttribute(positions, 3));
  scene.add(new THREE.Points(starGeo, new THREE.PointsMaterial({ color: 0xfff6d8, size: 0.12 })));

  const moonMesh = new THREE.Mesh(
    new THREE.SphereGeometry(1.4, 20, 20),
    new THREE.MeshBasicMaterial({ color: 0xf7f0d8 })
  );
  moonMesh.position.set(-18, 22, -12);
  scene.add(moonMesh);

  const resize = () => {
    const w = canvas.clientWidth || window.innerWidth;
    const h = canvas.clientHeight || window.innerHeight * 0.92;
    camera.aspect = w / h;
    camera.updateProjectionMatrix();
    renderer.setSize(w, h, false);
  };
  resize();
  window.addEventListener("resize", resize);

  let targetRot = 0;
  let rot = 0.35;
  window.addEventListener("pointermove", (e) => {
    targetRot = ((e.clientX / window.innerWidth) - 0.5) * 0.9;
  });

  const clock = new THREE.Clock();
  const tick = () => {
    const t = clock.getElapsedTime();
    rot += (targetRot - rot) * 0.04;
    camera.position.x = Math.sin(0.12 * t + rot) * 13;
    camera.position.z = Math.cos(0.12 * t + rot) * 13;
    camera.position.y = 5.8 + Math.sin(t * 0.3) * 0.35;
    camera.lookAt(0, 1.4, 2);
    fire.intensity = 1.8 + Math.sin(t * 6) * 0.35;
    tents.forEach((tent, i) => {
      tent.position.y = Math.sin(t * 0.8 + i) * 0.03;
    });
    renderer.render(scene, camera);
    requestAnimationFrame(tick);
  };
  tick();
}
