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
        <div class="pdf-loading text-center py-5">
            <div class="spinner-border text-primary" role="status">
                <span class="visually-hidden">Loading PDF...</span>
            </div>
            <p class="mt-2 text-muted">Loading document...</p>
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
            <div class="text-center py-5 text-danger">
                <i class="bi bi-exclamation-triangle display-4"></i>
                <p class="mt-2">Failed to load PDF document.</p>
                <small class="text-muted">${err.message || 'Unknown error'}</small>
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

// ── Barcode Drag-to-Place Overlay ─────────────────────────────────────

let barcodeOverlay = null;
let barcodeState = null;

/**
 * Enable barcode stamp mode: shows a draggable barcode image overlay on page 1.
 * @param {string} containerId - DOM id of the pdf container
 * @param {string} barcodeImageUrl - URL to the barcode PNG image
 */
export function enableBarcodeStamp(containerId, barcodeImageUrl) {
    disableBarcodeStamp();

    const container = document.getElementById(containerId);
    if (!container || renderedCanvases.length === 0) return;

    const canvas = renderedCanvases[0];
    const pageDiv = canvas.parentElement;

    // Make page div the positioning context
    pageDiv.style.position = 'relative';

    // Default barcode size: ~25% of page width, proportional height (~8%)
    const defaultWidthPct = 0.25;
    const defaultHeightPct = 0.08;
    const defaultXPct = 0.70;
    const defaultYPct = 0.03;

    // Create overlay image
    const overlay = document.createElement('img');
    overlay.src = barcodeImageUrl;
    overlay.draggable = false;
    overlay.style.cssText = `
        position: absolute;
        cursor: grab;
        border: 2px dashed #0d6efd;
        background: rgba(255,255,255,0.85);
        z-index: 10;
        user-select: none;
        -webkit-user-select: none;
    `;

    // Set initial position and size based on canvas dimensions
    const setOverlayPosition = (xPct, yPct, wPct, hPct) => {
        overlay.style.left = (xPct * canvas.offsetWidth) + 'px';
        overlay.style.top = (yPct * canvas.offsetHeight) + 'px';
        overlay.style.width = (wPct * canvas.offsetWidth) + 'px';
        overlay.style.height = (hPct * canvas.offsetHeight) + 'px';
    };

    setOverlayPosition(defaultXPct, defaultYPct, defaultWidthPct, defaultHeightPct);

    // Drag state
    let isDragging = false;
    let dragOffsetX = 0;
    let dragOffsetY = 0;

    const startDrag = (clientX, clientY) => {
        isDragging = true;
        const rect = overlay.getBoundingClientRect();
        dragOffsetX = clientX - rect.left;
        dragOffsetY = clientY - rect.top;
        overlay.style.cursor = 'grabbing';
    };

    const doDrag = (clientX, clientY) => {
        if (!isDragging) return;
        const canvasRect = canvas.getBoundingClientRect();
        let newLeft = clientX - canvasRect.left - dragOffsetX;
        let newTop = clientY - canvasRect.top - dragOffsetY;

        // Constrain to canvas boundaries
        const overlayW = overlay.offsetWidth;
        const overlayH = overlay.offsetHeight;
        newLeft = Math.max(0, Math.min(newLeft, canvas.offsetWidth - overlayW));
        newTop = Math.max(0, Math.min(newTop, canvas.offsetHeight - overlayH));

        overlay.style.left = newLeft + 'px';
        overlay.style.top = newTop + 'px';
    };

    const endDrag = () => {
        isDragging = false;
        overlay.style.cursor = 'grab';
    };

    // Mouse events
    overlay.addEventListener('mousedown', (e) => {
        e.preventDefault();
        startDrag(e.clientX, e.clientY);
    });

    document.addEventListener('mousemove', (e) => doDrag(e.clientX, e.clientY));
    document.addEventListener('mouseup', endDrag);

    // Touch events
    overlay.addEventListener('touchstart', (e) => {
        e.preventDefault();
        const touch = e.touches[0];
        startDrag(touch.clientX, touch.clientY);
    }, { passive: false });

    document.addEventListener('touchmove', (e) => {
        if (isDragging) {
            e.preventDefault();
            const touch = e.touches[0];
            doDrag(touch.clientX, touch.clientY);
        }
    }, { passive: false });

    document.addEventListener('touchend', endDrag);

    pageDiv.appendChild(overlay);
    barcodeOverlay = overlay;
    barcodeState = {
        canvas,
        pageDiv,
        mouseMoveHandler: (e) => doDrag(e.clientX, e.clientY),
        mouseUpHandler: endDrag,
        touchMoveHandler: (e) => {
            if (isDragging) {
                e.preventDefault();
                doDrag(e.touches[0].clientX, e.touches[0].clientY);
            }
        },
        touchEndHandler: endDrag
    };

    // Scroll to page 1 so user can see the overlay
    pageDiv.scrollIntoView({ behavior: 'smooth', block: 'start' });
}

/**
 * Get the current barcode overlay position as percentages of page 1 dimensions.
 * @returns {{ xPercent: number, yPercent: number, widthPercent: number, heightPercent: number } | null}
 */
export function getBarcodePosition() {
    if (!barcodeOverlay || !barcodeState) return null;

    const canvas = barcodeState.canvas;
    const overlay = barcodeOverlay;

    return {
        xPercent: overlay.offsetLeft / canvas.offsetWidth,
        yPercent: overlay.offsetTop / canvas.offsetHeight,
        widthPercent: overlay.offsetWidth / canvas.offsetWidth,
        heightPercent: overlay.offsetHeight / canvas.offsetHeight
    };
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

/**
 * Remove the barcode overlay and clean up event listeners.
 */
export function disableBarcodeStamp() {
    if (barcodeOverlay && barcodeOverlay.parentElement) {
        barcodeOverlay.parentElement.removeChild(barcodeOverlay);
    }

    if (barcodeState) {
        document.removeEventListener('mousemove', barcodeState.mouseMoveHandler);
        document.removeEventListener('mouseup', barcodeState.mouseUpHandler);
        document.removeEventListener('touchmove', barcodeState.touchMoveHandler);
        document.removeEventListener('touchend', barcodeState.touchEndHandler);
    }

    barcodeOverlay = null;
    barcodeState = null;
}
