// PDF.js viewer module for Blazor interop
// Uses PDF.js 4.x ES module API — renders all pages into a scrollable container

let pdfDoc = null;
let renderedCanvases = [];

/**
 * Initialize the PDF viewer: load a PDF and render all pages into the container.
 * @param {string} containerId - DOM id of the container div
 * @param {string} pdfUrl - URL to fetch the PDF from
 * @param {number} scale - Render scale (default 1.5)
 * @returns {Promise<{pageCount: number, error: string|null}>}
 */
export async function initPdfViewer(containerId, pdfUrl, scale) {
    const container = document.getElementById(containerId);
    if (!container) {
        return { pageCount: 0, error: 'Container not found' };
    }

    // Show loading spinner
    container.innerHTML = `
        <div class="text-center py-12">
            <span class="pal-spinner text-white"></span>
            <p class="mt-3 text-neutral-300 text-sm">Loading document...</p>
        </div>`;

    try {
        const pdfjsLib = await import('/lib/pdfjs/pdf.min.mjs');
        pdfjsLib.GlobalWorkerOptions.workerSrc = '/lib/pdfjs/pdf.worker.min.mjs';

        const loadingTask = pdfjsLib.getDocument(pdfUrl);
        pdfDoc = await loadingTask.promise;

        // Clear loading spinner
        container.innerHTML = '';
        renderedCanvases = [];

        const renderScale = scale || 1.5;

        // Render all pages
        for (let pageNum = 1; pageNum <= pdfDoc.numPages; pageNum++) {
            const page = await pdfDoc.getPage(pageNum);
            const viewport = page.getViewport({ scale: renderScale });

            // Create wrapper div for each page
            const pageDiv = document.createElement('div');
            pageDiv.className = 'pdf-page';
            pageDiv.style.cssText = `
                margin: 0 auto 16px auto;
                box-shadow: 0 2px 8px rgba(0,0,0,0.15);
                border: 1px solid #dee2e6;
                width: ${viewport.width}px;
            `;

            const canvas = document.createElement('canvas');
            canvas.width = viewport.width;
            canvas.height = viewport.height;
            canvas.style.display = 'block';

            const ctx = canvas.getContext('2d');
            await page.render({ canvasContext: ctx, viewport: viewport }).promise;

            pageDiv.appendChild(canvas);
            container.appendChild(pageDiv);
            renderedCanvases.push(canvas);
        }

        return { pageCount: pdfDoc.numPages, error: null };
    } catch (err) {
        console.error('PDF viewer error:', err);
        container.innerHTML = `
            <div class="text-center py-5 text-pal-danger">
                <i class="bi bi-exclamation-triangle text-3xl"></i>
                <p class="mt-2">Failed to load PDF document.</p>
                <small class="text-pal-text-muted">${err.message || 'Unknown error'}</small>
            </div>`;
        return { pageCount: 0, error: err.message || 'Unknown error' };
    }
}

/**
 * Destroy the PDF viewer and free resources.
 * @param {string} containerId - DOM id of the container div
 */
export async function destroyPdfViewer(containerId) {
    if (pdfDoc) {
        await pdfDoc.destroy();
        pdfDoc = null;
    }
    renderedCanvases = [];

    const container = document.getElementById(containerId);
    if (container) {
        container.innerHTML = '';
    }
}

/**
 * Get the total page count of the loaded PDF.
 * @returns {number}
 */
export function getPageCount() {
    return pdfDoc ? pdfDoc.numPages : 0;
}

// ── Page 1 Thumbnail Preview ──────────────────────────────────────────

/**
 * Render page 1 of a PDF as a thumbnail into a container.
 * @param {string} containerId - DOM id of the thumbnail container
 * @param {string} pdfUrl - URL to fetch the PDF from
 * @param {number} maxWidth - Max width of the thumbnail in pixels
 * @returns {Promise<{pageCount: number, error: string|null}>}
 */
export async function renderThumbnail(containerId, pdfUrl, maxWidth) {
    const container = document.getElementById(containerId);
    if (!container) return { pageCount: 0, error: 'Container not found' };

    container.innerHTML = `
        <div class="flex items-center justify-center py-8">
            <span class="pal-spinner text-pal-accent"></span>
        </div>`;

    try {
        const pdfjsLib = await import('/lib/pdfjs/pdf.min.mjs');
        pdfjsLib.GlobalWorkerOptions.workerSrc = '/lib/pdfjs/pdf.worker.min.mjs';

        const doc = await pdfjsLib.getDocument(pdfUrl).promise;
        const numPages = doc.numPages;
        const page = await doc.getPage(1);
        const unscaledViewport = page.getViewport({ scale: 1 });
        const thumbScale = (maxWidth || 500) / unscaledViewport.width;
        const viewport = page.getViewport({ scale: thumbScale });

        container.innerHTML = '';

        const canvas = document.createElement('canvas');
        canvas.width = viewport.width;
        canvas.height = viewport.height;
        canvas.style.display = 'block';
        canvas.style.width = '100%';
        canvas.style.height = 'auto';

        await page.render({ canvasContext: canvas.getContext('2d'), viewport }).promise;

        container.appendChild(canvas);
        await doc.destroy();
        return { pageCount: numPages, error: null };
    } catch (err) {
        container.innerHTML = `
            <div class="text-center py-4 text-pal-text-muted text-xs">
                <i class="bi bi-file-earmark-x text-lg"></i>
                <p class="mt-1">Preview unavailable</p>
            </div>`;
        return { pageCount: 0, error: err.message };
    }
}

// ── Print Page 1 ──────────────────────────────────────────────────────

/**
 * Opens page 1 PDF in a new browser tab for printing.
 * @param {string} url - URL to the page 1 PDF endpoint
 */
export function printPage1(url) {
    const printWindow = window.open(url, '_blank');
    if (printWindow) {
        printWindow.addEventListener('load', () => {
            // Give the PDF viewer a moment to render, then trigger print
            setTimeout(() => {
                try { printWindow.print(); } catch (e) { /* cross-origin or popup blocked */ }
            }, 1000);
        });
    }
}

// ── Barcode Stamp Drag ───────────────────────────────────────────────

let stampOverlay = null;
let stampCleanup = null;

/**
 * Shows a draggable + resizable barcode label overlay on page 1.
 * Default: 25% page width, top-right. Resizable 10%-50% of page width.
 */
export function showStampOverlay(containerId, labelImageUrl) {
    hideStampOverlay();

    const container = document.getElementById(containerId);
    if (!container || renderedCanvases.length === 0) return;

    const canvas = renderedCanvases[0];
    const pageDiv = canvas.parentElement;
    pageDiv.style.position = 'relative';

    const aspect = 3; // 3:1 width:height
    const minWPct = 0.10, maxWPct = 0.50;
    let wPct = 0.25;
    let w = wPct * canvas.offsetWidth;
    let h = w / aspect;
    let xPos = canvas.offsetWidth - w - canvas.offsetWidth * 0.03;
    let yPos = canvas.offsetHeight * 0.03;

    // Wrapper for overlay + resize handle
    const wrapper = document.createElement('div');
    wrapper.style.cssText = `
        position: absolute;
        left: ${xPos}px; top: ${yPos}px;
        width: ${w}px; height: ${h}px;
        border: 2px solid #1E3A5F;
        background: rgba(255,255,255,0.95);
        z-index: 10;
        user-select: none; -webkit-user-select: none;
        box-shadow: 0 2px 8px rgba(0,0,0,0.15);
        cursor: grab;
    `;

    const img = document.createElement('img');
    img.src = labelImageUrl;
    img.draggable = false;
    img.style.cssText = 'width:100%;height:100%;pointer-events:none;display:block;';
    wrapper.appendChild(img);

    // Resize handle (bottom-right corner)
    const handle = document.createElement('div');
    handle.style.cssText = `
        position:absolute; bottom:-4px; right:-4px;
        width:12px; height:12px;
        background:#1E3A5F; cursor:nwse-resize;
        border:1px solid white; z-index:11;
    `;
    wrapper.appendChild(handle);

    // Drag logic
    let dragging = false, resizing = false, offX = 0, offY = 0;

    const onDown = (cx, cy) => {
        dragging = true;
        const r = wrapper.getBoundingClientRect();
        offX = cx - r.left;
        offY = cy - r.top;
        wrapper.style.cursor = 'grabbing';
    };
    const onMove = (cx, cy) => {
        if (resizing) {
            const cr = canvas.getBoundingClientRect();
            let newW = cx - cr.left - parseFloat(wrapper.style.left);
            newW = Math.max(minWPct * canvas.offsetWidth, Math.min(newW, maxWPct * canvas.offsetWidth));
            let newH = newW / aspect;
            wrapper.style.width = newW + 'px';
            wrapper.style.height = newH + 'px';
            return;
        }
        if (!dragging) return;
        const cr = canvas.getBoundingClientRect();
        let x = cx - cr.left - offX;
        let y = cy - cr.top - offY;
        x = Math.max(0, Math.min(x, canvas.offsetWidth - wrapper.offsetWidth));
        y = Math.max(0, Math.min(y, canvas.offsetHeight - wrapper.offsetHeight));
        wrapper.style.left = x + 'px';
        wrapper.style.top = y + 'px';
    };
    const onUp = () => { dragging = false; resizing = false; wrapper.style.cursor = 'grab'; };

    // Resize handle events
    handle.addEventListener('mousedown', (e) => { e.preventDefault(); e.stopPropagation(); resizing = true; });
    handle.addEventListener('touchstart', (e) => { e.preventDefault(); e.stopPropagation(); resizing = true; }, { passive: false });

    const mm = (e) => onMove(e.clientX, e.clientY);
    const mu = onUp;
    const tm = (e) => { if (dragging || resizing) { e.preventDefault(); onMove(e.touches[0].clientX, e.touches[0].clientY); } };

    wrapper.addEventListener('mousedown', (e) => { if (e.target !== handle) { e.preventDefault(); onDown(e.clientX, e.clientY); } });
    wrapper.addEventListener('touchstart', (e) => { if (e.target !== handle) { e.preventDefault(); onDown(e.touches[0].clientX, e.touches[0].clientY); } }, { passive: false });
    document.addEventListener('mousemove', mm);
    document.addEventListener('mouseup', mu);
    document.addEventListener('touchmove', tm, { passive: false });
    document.addEventListener('touchend', mu);

    pageDiv.appendChild(wrapper);
    stampOverlay = wrapper;
    stampCleanup = () => {
        document.removeEventListener('mousemove', mm);
        document.removeEventListener('mouseup', mu);
        document.removeEventListener('touchmove', tm);
        document.removeEventListener('touchend', mu);
    };

    // Scroll to page 1
    pageDiv.scrollIntoView({ behavior: 'smooth', block: 'start' });
}

/**
 * Returns the current overlay position as percentages of the canvas.
 */
export function getStampPosition() {
    if (!stampOverlay || renderedCanvases.length === 0) return null;
    const canvas = renderedCanvases[0];
    return {
        xPercent: parseFloat(stampOverlay.style.left) / canvas.offsetWidth,
        yPercent: parseFloat(stampOverlay.style.top) / canvas.offsetHeight,
        widthPercent: stampOverlay.offsetWidth / canvas.offsetWidth,
        heightPercent: stampOverlay.offsetHeight / canvas.offsetHeight
    };
}

/**
 * Removes the stamp overlay.
 */
export function hideStampOverlay() {
    if (stampOverlay) {
        stampOverlay.remove();
        stampOverlay = null;
    }
    if (stampCleanup) {
        stampCleanup();
        stampCleanup = null;
    }
}
