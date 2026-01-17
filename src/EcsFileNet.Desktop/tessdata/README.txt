Tesseract OCR Language Data Files
==================================

This folder contains trained data files for Tesseract OCR.
These files are required for OCR functionality but are not included
in the repository due to their large size (15-40MB each).

REQUIRED FILES
--------------
- ara.traineddata  (Arabic language model, ~15MB)
- eng.traineddata  (English language model, ~40MB)

DOWNLOAD INSTRUCTIONS
---------------------
1. Visit: https://github.com/tesseract-ocr/tessdata_best

2. Download the following files:
   - ara.traineddata: https://github.com/tesseract-ocr/tessdata_best/raw/main/ara.traineddata
   - eng.traineddata: https://github.com/tesseract-ocr/tessdata_best/raw/main/eng.traineddata

3. Place the downloaded .traineddata files in this folder.

NOTES
-----
- Use "tessdata_best" (not "tessdata_fast") for better Arabic OCR accuracy.
- These files are trained on Tesseract 5.x and provide LSTM-based recognition.
- The application will gracefully handle missing tessdata files by disabling
  OCR functionality until the files are installed.

For more information, see:
https://github.com/tesseract-ocr/tesseract
