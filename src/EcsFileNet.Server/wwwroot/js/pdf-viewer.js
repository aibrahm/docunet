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
