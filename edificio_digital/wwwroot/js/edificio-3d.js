// Edificio 3D UNAMAD — Three.js (global THREE v0.149)
window.EdificioDigital = window.EdificioDigital || {};

(function () {
    const instances = new Map();
    let threeLoadPromise = null;
    const THREE_CDN = "https://cdn.jsdelivr.net/npm/three@0.149.0/build/three.min.js";

    const COLORS = {
        red: 0xc62828,
        redDark: 0x8e1c1c,
        glass: 0x1a2744,
        glassDeep: 0x0f1729,
        frame: 0xe8eaef,
        mullion: 0xfafafa,
        white: 0xffffff,
        ground: 0xe8ecf2,
        green: 0x2e7d32
    };

    function loadThree() {
        if (typeof THREE !== "undefined") return Promise.resolve();
        if (threeLoadPromise) return threeLoadPromise;
        threeLoadPromise = new Promise((resolve, reject) => {
            const existing = document.querySelector(`script[src="${THREE_CDN}"]`);
            if (existing) {
                existing.addEventListener("load", () => resolve());
                existing.addEventListener("error", () => reject(new Error("Three.js falló")));
                return;
            }
            const s = document.createElement("script");
            s.src = THREE_CDN;
            s.async = false;
            s.onload = () => {
                if (typeof THREE === "undefined") {
                    reject(new Error("THREE no expuesto en window"));
                } else {
                    resolve();
                }
            };
            s.onerror = () => reject(new Error("No se pudo cargar Three.js"));
            document.head.appendChild(s);
        });
        return threeLoadPromise;
    }

    async function waitForCanvasSize(canvas, attempts = 40) {
        const parent = canvas.parentElement;
        for (let i = 0; i < attempts; i++) {
            const w = parent?.clientWidth || canvas.clientWidth || 0;
            const h = parent?.clientHeight || canvas.clientHeight || 0;
            if (w >= 100 && h >= 100) return { width: w, height: h };
            await new Promise((r) => requestAnimationFrame(r));
        }
        return { width: 520, height: 400 };
    }

    function mat(color, opts = {}) {
        return new THREE.MeshStandardMaterial({
            color,
            metalness: opts.metalness ?? 0.2,
            roughness: opts.roughness ?? 0.5,
            transparent: !!opts.transparent,
            opacity: opts.opacity ?? 1,
            emissive: opts.emissive ?? 0x000000,
            emissiveIntensity: opts.emissiveIntensity ?? 0
        });
    }

    function createUnamadBuilding() {
        const group = new THREE.Group();
        const redMat = mat(COLORS.red, { roughness: 0.62 });
        const redDarkMat = mat(COLORS.redDark, { roughness: 0.68 });
        const glassMat = mat(COLORS.glass, {
            metalness: 0.65,
            roughness: 0.12,
            transparent: true,
            opacity: 0.94,
            emissive: COLORS.glassDeep,
            emissiveIntensity: 0.45
        });
        const frameMat = mat(COLORS.frame, { roughness: 0.38 });
        const mullionMat = mat(COLORS.mullion, { roughness: 0.3 });

        const floors = 8;
        const floorH = 0.48;
        const totalH = floors * floorH + 0.35;
        const facadeW = 3.8;
        const facadeD = 1.05;
        const pillarW = 0.42;
        const bayW = (facadeW - pillarW * 2) / 2;
        const cols = 4;
        const winW = (bayW - 0.08) / cols;
        const winH = floorH - 0.12;

        const pillarGeo = new THREE.BoxGeometry(pillarW, totalH, facadeD + 0.1);
        const pillarL = new THREE.Mesh(pillarGeo, redMat);
        pillarL.position.set(-facadeW / 2 + pillarW / 2, totalH / 2, 0);
        group.add(pillarL);

        const pillarR = new THREE.Mesh(pillarGeo, redDarkMat);
        pillarR.position.set(facadeW / 2 - pillarW / 2, totalH / 2, 0);
        group.add(pillarR);

        const topFrame = new THREE.Mesh(
            new THREE.BoxGeometry(facadeW + 0.14, 0.24, facadeD + 0.12),
            redMat
        );
        topFrame.position.y = totalH + 0.12;
        group.add(topFrame);

        const sign = new THREE.Mesh(
            new THREE.BoxGeometry(facadeW * 0.5, 0.3, 0.14),
            mat(COLORS.white, { emissive: 0x666666, emissiveIntensity: 0.12, roughness: 0.25 })
        );
        sign.position.set(0, totalH + 0.42, facadeD / 2 + 0.1);
        group.add(sign);

        const logo = new THREE.Mesh(
            new THREE.CylinderGeometry(0.16, 0.16, 0.05, 32),
            mat(COLORS.green, { roughness: 0.45 })
        );
        logo.rotation.x = Math.PI / 2;
        logo.position.set(facadeW * 0.24, totalH + 0.42, facadeD / 2 + 0.12);
        group.add(logo);

        const lobbyBand = new THREE.Mesh(
            new THREE.BoxGeometry(facadeW, 0.45, facadeD + 0.08),
            redMat
        );
        lobbyBand.position.y = 0.22;
        group.add(lobbyBand);

        const bayOffsets = [
            -facadeW / 2 + pillarW + bayW / 2,
            facadeW / 2 - pillarW - bayW / 2
        ];

        bayOffsets.forEach((bx, bayIdx) => {
            const backing = new THREE.Mesh(
                new THREE.BoxGeometry(bayW, totalH - 0.45, 0.08),
                frameMat
            );
            backing.position.set(bx, totalH / 2 + 0.2, -facadeD / 2 + 0.05);
            group.add(backing);

            for (let f = 0; f < floors; f++) {
                for (let c = 0; c < cols; c++) {
                    const wx = bx - bayW / 2 + winW / 2 + 0.04 + c * (winW + 0.025);
                    const wy = 0.58 + f * floorH + winH / 2;
                    const isAwning = (f + c + bayIdx) % 4 === 0;
                    const pane = new THREE.Mesh(
                        new THREE.BoxGeometry(winW, winH, 0.06),
                        glassMat
                    );
                    pane.position.set(wx, wy, facadeD / 2 - 0.02);
                    if (isAwning) pane.rotation.x = -0.38;
                    group.add(pane);
                }
                const hMullion = new THREE.Mesh(
                    new THREE.BoxGeometry(bayW, 0.03, 0.08),
                    mullionMat
                );
                hMullion.position.set(bx, 0.58 + f * floorH, facadeD / 2);
                group.add(hMullion);
            }
        });

        const plinth = new THREE.Mesh(
            new THREE.BoxGeometry(facadeW + 1.4, 0.08, facadeD + 1.5),
            mat(COLORS.ground, { roughness: 0.88 })
        );
        plinth.position.y = 0.04;
        group.add(plinth);

        group.scale.set(1.2, 1.2, 1.2);
        return group;
    }

    async function initCanvas(canvas) {
        if (!canvas || !(canvas instanceof HTMLCanvasElement)) {
            console.warn("[Edificio3d] canvas inválido");
            return null;
        }

        const domId = canvas.id || `ed-3d-${Math.random().toString(36).slice(2, 9)}`;
        canvas.id = domId;
        if (instances.has(domId)) return domId;

        await loadThree();

        const { width, height } = await waitForCanvasSize(canvas);
        const parent = canvas.closest(".ed-hero-3d");

        const scene = new THREE.Scene();

        const camera = new THREE.PerspectiveCamera(42, width / height, 0.1, 200);
        camera.position.set(4.2, 3.4, 6.2);

        const renderer = new THREE.WebGLRenderer({
            canvas,
            alpha: true,
            antialias: true,
            powerPreference: "high-performance"
        });

        if (!renderer.getContext()) {
            console.warn("[Edificio3d] WebGL no disponible");
            return null;
        }

        renderer.setPixelRatio(Math.min(window.devicePixelRatio || 1, 2));
        renderer.setSize(width, height, false);
        renderer.setClearColor(0x000000, 0);

        scene.add(new THREE.AmbientLight(0xffffff, 0.85));
        const sun = new THREE.DirectionalLight(0xffffff, 1.2);
        sun.position.set(8, 14, 10);
        scene.add(sun);
        const rim = new THREE.DirectionalLight(0xff8888, 0.5);
        rim.position.set(-6, 5, -4);
        scene.add(rim);
        const fill = new THREE.DirectionalLight(0xaac8ff, 0.35);
        fill.position.set(0, 3, -8);
        scene.add(fill);

        const building = createUnamadBuilding();
        building.position.y = 0.1;

        const target = new THREE.Vector3(0, 2.6, 0);
        let animationId = 0;
        const start = performance.now();
        const baseRot = -0.38;

        const animate = (now) => {
            const t = (now - start) * 0.0003;
            building.rotation.y = baseRot + Math.sin(t) * 0.1;
            building.position.y = 0.1 + Math.sin(t * 1.3) * 0.03;
            camera.position.x = 4.2 + Math.cos(t * 0.6) * 0.3;
            camera.position.z = 6.2 + Math.sin(t * 0.6) * 0.3;
            camera.lookAt(target);
            renderer.render(scene, camera);
            animationId = requestAnimationFrame(animate);
        };
        animationId = requestAnimationFrame(animate);

        const onResize = () => {
            const stage = canvas.parentElement;
            const w = Math.max(stage?.clientWidth || 280, 280);
            const h = Math.max(stage?.clientHeight || 320, 320);
            camera.aspect = w / h;
            camera.updateProjectionMatrix();
            renderer.setSize(w, h, false);
        };

        const resizeObserver = new ResizeObserver(onResize);
        if (canvas.parentElement) resizeObserver.observe(canvas.parentElement);

        if (parent) parent.classList.add("ed-hero-3d--ready");

        instances.set(domId, {
            renderer,
            animationId,
            resizeObserver,
            dispose: () => {
                cancelAnimationFrame(animationId);
                resizeObserver.disconnect();
                renderer.dispose();
                scene.traverse((obj) => {
                    if (obj.geometry) obj.geometry.dispose();
                    if (obj.material) {
                        const mats = Array.isArray(obj.material) ? obj.material : [obj.material];
                        mats.forEach((m) => m.dispose());
                    }
                });
                if (parent) parent.classList.remove("ed-hero-3d--ready");
            }
        });

        return domId;
    }

    EdificioDigital.initEdificio3dById = async function (canvasId) {
        const canvas = document.getElementById(canvasId);
        if (!canvas) {
            console.warn("[Edificio3d] No se encontró #" + canvasId);
            return null;
        }
        try {
            return await initCanvas(canvas);
        } catch (err) {
            console.error("[Edificio3d]", err);
            return null;
        }
    };

    EdificioDigital.initEdificio3d = async function (canvas) {
        try {
            return await initCanvas(canvas);
        } catch (err) {
            console.error("[Edificio3d]", err);
            return null;
        }
    };

    EdificioDigital.disposeEdificio3d = function (canvasId) {
        const inst = instances.get(canvasId);
        if (!inst) return;
        inst.dispose();
        instances.delete(canvasId);
    };
})();
