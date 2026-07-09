import path from "node:path";
import { defineConfig } from "vite";
import fg from "fast-glob";
import { jsDir, rootDir } from "./vite/path";
import { createFilter } from "@rollup/pluginutils";
import Handlebars from "handlebars";
import tsconfigPaths from "vite-tsconfig-paths";

const entries = {};

// typescript files
const commonTsFiles = fg.sync([
  fg.convertPathToPattern(path.join(jsDir, "dotcom", "typescripts")) +
    "/main-es-module.ts",
]);

commonTsFiles.forEach((file) => {
  const fileName = path.parse(file).name;

  entries[fileName] = file;
});

const vitePluginHbs = () => {
  const filter = createFilter("**/*.hbs");

  return {
    name: "vite-plugin-hbs",
    transform(src, id) {
      if (!filter(id)) return null;

      const precompiled = Handlebars.precompile(src);

      const code = `
          import Handlebars from 'handlebars/runtime';
          export default Handlebars.template(${precompiled});
        `;

      return {
        code,
        map: null,
      };
    },
  };
};

const mergeChunks = (id: string) => {
  const tsFolder = fg.convertPathToPattern(
    path.join(jsDir, "dotcom", "typescripts")
  );
  const idPath = fg.convertPathToPattern(id);

  if (
    idPath.includes(
      fg.convertPathToPattern(path.join(tsFolder, "helpers", "apiEndpoints"))
    ) ||
    idPath.includes(
      fg.convertPathToPattern(path.join(tsFolder, "globalization-util"))
    ) ||
    idPath.includes(
      fg.convertPathToPattern(path.join(tsFolder, "common-utils"))
    ) ||
    idPath.includes(
      fg.convertPathToPattern(
        path.join(tsFolder, "helpers", "dataLayerService")
      )
    ) ||
    idPath.includes(
      fg.convertPathToPattern(path.join(tsFolder, "helpers", "breakpoint"))
    ) ||
    idPath.includes(
      fg.convertPathToPattern(path.join(tsFolder, "listing-page-extension"))
    ) ||
    idPath.includes(
      fg.convertPathToPattern(path.join(tsFolder, "base-listing-manager"))
    ) ||
    idPath.includes(
      fg.convertPathToPattern(path.join(tsFolder, "loading"))
    ) ||
    idPath.includes(
      fg.convertPathToPattern(path.join(tsFolder, "eri-unique-id"))
    ) ||
    idPath.includes(
      fg.convertPathToPattern(path.join(jsDir, "eds-modules", "modal"))
    )
  ) {
    return "common";
  }

  if (idPath.includes("pixi.js")) {
    return "pixi";
  }
};

export default defineConfig({
  plugins: [tsconfigPaths(), vitePluginHbs()],
  build: {
    rollupOptions: {
      input: entries,
      output: {
        entryFileNames: "[name].js",
        dir: path.resolve(rootDir, "wwwroot", "Static", "js"),
        chunkFileNames: "chunks/[name]-[hash].js",
        manualChunks: mergeChunks,
      },
    },
    modulePreload: false,
  },
  resolve: {
    alias: {
      "handlebars.runtime": "handlebars/runtime",
    },
  },
});
