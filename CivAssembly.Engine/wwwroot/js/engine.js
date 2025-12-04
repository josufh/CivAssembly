let canvas = null;
let context = null;
let initialized = false;
let lastFrame = null;

export function init(canvasId) {
    if (initialized)
        return;

    canvas = document.getElementById(canvasId);
    if (!canvas) {
        console.error(`engine.init: canvas '${canvasId}' not found`);
        return;
    }

    context = canvas.getContext("2d");
    if (!context) {
        console.error("engine.init: 2D context not available");
        return;
    }

    function resize() {
        canvas.width = window.innerWidth;
        canvas.height = window.innerHeight;

        if (lastFrame) {
            drawFrame(lastFrame);
        }
    }

    window.addEventListener("resize", resize);
    resize();

    initialized = true;
}

export function render(frame) {
    if (!initialized || !context || !canvas) {
        console.warn("engine.render called before init");
        return;
    }

    lastFrame = frame;
    drawFrame(frame);
}

function drawFrame(frame) {
    if (!context || !canvas) {
        console.warn("engine.render called before init");
        return;
    }

    const clearColor = frame && frame.clearColor ? frame.clearColor : "#000";

    context.fillStyle = clearColor;
    context.fillRect(0, 0, canvas.width, canvas.height);

    const rectangles = frame && frame.rectangles ? frame.rectangles : [];
    for (let i = 0; i < rectangles.length; i++) {
        const rectangle = rectangles[i];
        context.fillStyle = rectangle.fill || "#fff";
        context.fillRect(rectangle.x, rectangle.y, rectangle.width, rectangle.height);
    }
}