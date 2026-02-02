#!/usr/bin/env python3
"""
EasyOCR text extraction script for Arabic and English documents.
Called by the .NET OcrService to extract text from images and PDFs.
"""
import sys
import os

# Suppress warnings
import warnings
warnings.filterwarnings('ignore')

import easyocr


def extract_text(image_path: str) -> str:
    """Extract text from an image using EasyOCR."""
    if not os.path.exists(image_path):
        print(f"Error: File not found: {image_path}", file=sys.stderr)
        return ""

    # Initialize EasyOCR with Arabic and English
    # gpu=False for CPU mode (more compatible)
    reader = easyocr.Reader(['ar', 'en'], gpu=False, verbose=False)

    # Run OCR
    # detail=0 returns just the text, not bounding boxes
    # paragraph=True merges text into paragraphs
    results = reader.readtext(image_path, detail=0, paragraph=True)

    if not results:
        return ""

    return '\n'.join(results)


def main():
    if len(sys.argv) < 2:
        print("Usage: ocr_extract.py <image_path>", file=sys.stderr)
        sys.exit(1)

    image_path = sys.argv[1]
    text = extract_text(image_path)
    print(text)


if __name__ == "__main__":
    main()
