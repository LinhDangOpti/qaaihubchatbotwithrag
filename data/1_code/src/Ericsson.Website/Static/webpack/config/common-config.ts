import path from "path";
import { Configuration, ProgressPlugin } from "webpack";
import { jsDir } from "../path";
import "../load-env";
import ConcatPlugin from "../plugins/concat-plugin";

const isDevelopment = process.env.MODE === "development";
const commonConfig: Configuration = {
  mode: process.env.MODE as "production" | "none" | "development" || "production",
  resolve: {
    extensions: [".ts", ".js"],
    alias: {
      "@dotcom": path.resolve(jsDir, "dotcom"),
      "@eds-modules": path.resolve(jsDir, "eds-modules"),
      "@handlebars": path.resolve(jsDir, "handlebars"),
    },
  },
  externals: [
    {
      handlebars: "amd handlebars.runtime",
      "handlebars.runtime": "amd handlebars.runtime",
      '@azure/msal-browser': 'msal-browser.min',
    },
  ],
  devtool: isDevelopment ? "inline-source-map" : false,
  optimization: {
    minimize: !isDevelopment,
  },
  module: {
    rules: [
      {
        test: /\.ts?$/,
        loader: "ts-loader",
        exclude: /node_modules/,
      },
      {
        test: /\.hbs$/,
        loader: "handlebars-loader",
        options: {
          runtime: "handlebars",
        }
      },
    ],
  },
  plugins: [
    new ProgressPlugin({
      percentBy: 'entries',
      handler(percentage, message, ...args) {
        process.stdout.write(`\nBuilding: ${(percentage * 100).toFixed(2)}% - ${message}`);
      }
    }),
    new ConcatPlugin(),
  ]
};

export default commonConfig;