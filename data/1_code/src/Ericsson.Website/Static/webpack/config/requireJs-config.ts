import fg from "fast-glob";
import path from "path";
import { jsDir, rootDir } from "../path";
import { Configuration } from "webpack";
import commonConfig from "./common-config";
import merge from "webpack-merge";

const ignoreFileNames = [
  "related-podcast-manager",
  "podcast-page",
  "manager-mkpl-list-search",
  "market-place-request-quote-manager",
  "filtered-market-place-listing-page",
  "channel-partner-list-manager",
  "blog-post-page",
  "related-blogs-manager",
  "filtered-blogs-manager",
  "author-related-contents-manager",
  "story-block",
  "filtered-news-manager",
  "generic-list-manager",
  "main-es-module",
  "rapp-filters",
];

const entries = {};

// handlebars files
const handlebarsBaseDir = path.join(jsDir, "handlebars");
const hbsFiles = fg.sync(fg.convertPathToPattern(handlebarsBaseDir) + "/**/*.hbs");

hbsFiles.forEach((file) => {
  const relativePath = path.relative(handlebarsBaseDir, file);
  const entryName = fg.convertPathToPattern(path.join(
    "handlebars",
    relativePath.replace(/\.hbs$/, "")
  ));

  entries[entryName] = file;
});

// eds-modules files
const edsModuleFiles = fg.sync(fg.convertPathToPattern(path.join(jsDir, "eds-modules")) + "/*.{ts,js}");

edsModuleFiles.forEach((file) => {
  const fileName = path.parse(file).name;
  const nameCamelCase = fileName
    .split("-")
    .reduce((acc, currentValue, currentIndex) => {
      return currentIndex === 0
        ? currentValue
        : acc + currentValue.charAt(0).toUpperCase() + currentValue.slice(1);
    }, "");

  entries[nameCamelCase] = file;
});

// typescript files
const commonTsFiles = fg.sync([
  fg.convertPathToPattern(path.join(jsDir, "dotcom", "typescripts")) + "/*.{ts,js}",
  fg.convertPathToPattern(path.join(jsDir, "external-libraries")) + "/*.{ts,js}",
]);
const commonTsFileNames: string[] = [];

commonTsFiles.forEach((file) => {
  const fileName = path.parse(file).name;

  if (ignoreFileNames.includes(fileName)) {
    return;
  }

  commonTsFileNames.push(fileName);

  entries[fileName] = file;
});

console.log("=============== Build requiredJS Typescripts ===============");

console.log([
  ...hbsFiles.slice(0, 2),
  "..........",
  ...edsModuleFiles.slice(0, 2),
  "..........",
  ...commonTsFiles.slice(commonTsFiles.length - 2),
]);

const requireJsConfig: Configuration = merge(commonConfig, {
  entry: entries,
  output: {
    filename: "[name].js",
    path: path.resolve(rootDir, "wwwroot", "Static", "js"),
    libraryTarget: "amd",
    library: "[name]",
  },
  externals: [
    function ({ request }, callback) {
      if (!request) {
        return callback();
      }

      const fileName = path.parse(request).name;

      if (/.hbs$/.test(request) && !path.isAbsolute(request)) {
        // Externalize to a commonjs module using the request path
        const newPath = request.replace(".hbs", "").replace("@", "");

        return callback(null, newPath);
      }

      // ignore eds-modules and replace by commonjs
      if (
        /eds-modules/.test(request) &&
        !path.isAbsolute(request) &&
        !request.includes("vendor")
      ) {
        const nameCamelCase = fileName
          .split("-")
          .reduce((acc, currentValue, currentIndex) => {
            return currentIndex === 0
              ? currentValue
              : acc +
                  currentValue.charAt(0).toUpperCase() +
                  currentValue.slice(1);
          }, "");

        return callback(null, `${nameCamelCase}`);
      }

      // ignore manual import entry and replace by commonjs
      if (
        commonTsFileNames.includes(fileName) &&
        !path.isAbsolute(request) &&
        !/.hbs$/.test(request) &&
        !/eds-modules/.test(request)
      ) {
        return callback(null, `${fileName}`);
      }

      // Continue without externalizing the import
      callback();
    },
  ],
});

export default requireJsConfig;
