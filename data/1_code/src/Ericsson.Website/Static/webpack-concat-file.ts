import { rootDir } from "./webpack/path";

const path = require("path");
const fs = require("fs");

const concatenateFilesSync = (inputFiles: string[], outputFile: string, callback: (error: Error | null) => void) => {
  let combinedContent = '';
  let error: Error | null = null;
  
  try {
    inputFiles.forEach(file => {
      const content = fs.readFileSync(file, 'utf8');
      combinedContent += content;
    });
    
    fs.writeFileSync(outputFile, combinedContent, 'utf8');
  } catch (e) {
    error = e as Error;
  }

  !!callback && callback(error);
};

console.log("--------Start concat and bundle file---------");

concatenateFilesSync(
  [
    path.resolve(rootDir + "/wwwroot/Static/js/main.js"),
  ],
  rootDir + "/wwwroot/Static/js/global.bundle.js",
  function (err) {
    if (err) {
      console.log('File missing, waiting for another build');
    } else {
      console.log("done bundle global.bundle.js");
    }
  },
);

concatenateFilesSync(
  [
    path.resolve(rootDir + "/wwwroot/Static/js/lazy-load-image-mobile.js"),
    path.resolve(rootDir + "/wwwroot/Static/js/ls.bgset.min.js"),
    path.resolve(rootDir + "/wwwroot/Static/js/lazysizes.min.js"),
    path.resolve(rootDir + "/wwwroot/Static/js/require.js"),
  ],
  rootDir + "/wwwroot/Static/js/require-entry.js",
  function (err) {
    if (err) {
      console.log('File missing, waiting for another build');
    } else {
      console.log("done bundle require-entry.js");
    }
  },
);
