import fg from "fast-glob";
import path from "path";
import { Configuration } from "webpack";
import { jsDir, rootDir } from "../path";
import commonConfig from "./common-config";

console.log(
  "=============== Complie Non-RequiredJS Typescripts ==============="
);

const getEntries = () => {
  const entries = {};
  fg.sync(fg.convertPathToPattern(path.join(jsDir, "dotcom", "non-requiredJs", "src")) + "/**/*.ts").forEach((file) => {
    const fileName = path.basename(file, ".ts");
    entries[fileName] = `${file}`;
  });
  console.log(entries);

  return entries;
};

const nonRequireJsConfig: Configuration = {
  ...commonConfig,
  entry: getEntries,
  output: {
    filename: "[name].js",
    path: path.resolve(rootDir, "wwwroot", "Static", "js"),
  },
};

export default nonRequireJsConfig;
