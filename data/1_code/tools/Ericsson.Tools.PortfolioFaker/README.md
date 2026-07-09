# Ericsson.Tools.PortfolioFaker

## Overview

**Ericsson.Tools.PortfolioFaker** is a tool designed to generate and serve fake portfolio and Eridoc document data for testing and development purposes. It provides a set of Web APIs to retrieve and download document details, simulating the behavior of a real document management system.

## Features

### Scheduled Job
- Generates fake portfolio data from real API.
### Product
- Create and edit fake product data in CMS.
- Set child and parent relationships between products.
- Exposes RESTful APIs for product list and details.
### Eridoc
- Exposes RESTful APIs for document details and downloads.
- Caches API responses for improved performance.
- Supports querying by object ID or document number.
- Returns fake document files for download.

## API Endpoints

### Product APIs
- `[GET] /api/portfolio-faker/categories`: Retrieves a list of products.
- `[GET] /api/portfolio-faker/category?code={productCode}`: Retrieves details of a specific product by product code.

### Eridoc APIs
- `[GET] /api/eridoc-faker/document-details/{objectId}`: Retrieves document details by object ID.
- `[GET] /api/eridoc-faker/download-document/{objectId}`: Downloads the document file by object ID.
- `[GET] /api/eridoc-faker/document-details?number={docNumber}`: Retrieves document details by document number.
- `[GET] /api/eridoc-faker/download-document?number={docNumber}`: Downloads the document file by document number.

## Getting Started
### Prerequisites
1. Add reference to `Ericsson.Tools.PortfolioFaker` in `Ericsson.Website` project.
2. Point `PCAT API` in `appsetting.json` to Production environment.
3. Run `Ericsson.Website` project.
4. Go to admin GUI via `/episerver/cms`
5. Create a new page with type `Product Page Container Faker` and names exactly `Fake Portfolio`. Then publish it.
6. Go to scheduled jobs and run `Generate Fake Data From Real Data Job` to generate fake data. All generated data will be stored in `Fake Portfolio` page created in the previous step.
7. Go back to Edit GUI and open media widget. You should create a folder named `Eridoc Faker` under `For All Site` folder to store all fake Eridoc document file.
8. Upload a fake default document file named `eridoc-faker-document.pdf` to `Eridoc Faker` folder. This file will be used as the content for all fake Eridoc document downloads.
9. If you want to customize the fake document file, you can upload a new file with format name is `{document_object_id}.{format}` to `Eridoc Faker` folder. The new file will be used instead of default one.