import { defineConfig } from 'vitest/config';
import path from 'path';
import tsconfigPaths from 'vite-tsconfig-paths';
import { createFilter } from "@rollup/pluginutils";
import Handlebars from "handlebars";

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
}

export const srcRoot = __dirname;

export default defineConfig({
  plugins: [tsconfigPaths(), vitePluginHbs()],
  resolve: {
    alias: {
      'handlebars.runtime': 'handlebars/runtime',
      './related-podcast-manager.js': path.resolve(srcRoot, 'js/dotcom/typescripts/related-podcast-manager.ts'),
      './podcast-page.js': path.resolve(srcRoot, 'js/dotcom/typescripts/podcast-page.ts'),
      './manager-mkpl-list-search.js': path.resolve(srcRoot, 'js/dotcom/typescripts/manager-mkpl-list-search.ts'),
      './market-place-request-quote-manager.js': path.resolve(srcRoot, 'js/dotcom/typescripts/market-place-request-quote-manager.ts'),
      './filtered-market-place-listing-page.js': path.resolve(srcRoot, 'js/dotcom/typescripts/filtered-market-place-listing-page.ts'),
      './channel-partner-list-manager.js': path.resolve(srcRoot, 'js/dotcom/typescripts/channel-partner-list-manager.ts'),
      './blog-post-page.js': path.resolve(srcRoot, 'js/dotcom/typescripts/blog-post-page.ts'),
      './related-blogs-manager.js': path.resolve(srcRoot, 'js/dotcom/typescripts/related-blogs-manager.ts'),
      './filtered-blogs-manager.js': path.resolve(srcRoot, 'js/dotcom/typescripts/filtered-blogs-manager.ts'),
      './author-related-contents-manager.js': path.resolve(srcRoot, 'js/dotcom/typescripts/author-related-contents-manager.ts'),
      './story-block.js': path.resolve(srcRoot, 'js/dotcom/typescripts/story-block.ts'),
      './filtered-news-manager.js': path.resolve(srcRoot, 'js/dotcom/typescripts/filtered-news-manager.ts'),
      './generic-list-manager.js': path.resolve(srcRoot, 'js/dotcom/typescripts/generic-list-manager.ts'),
    },
  },
  test: {
    environment: 'happy-dom',
  },
})