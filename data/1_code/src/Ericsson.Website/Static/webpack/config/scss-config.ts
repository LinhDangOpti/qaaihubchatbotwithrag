import { Configuration, ProgressPlugin } from "webpack";
import fg from "fast-glob";
import path from "path";
import { rootDir, scssDir } from "../path";
import MiniCssExtractPlugin from "mini-css-extract-plugin";
import RemoveEmptyScriptsPlugin from "webpack-remove-empty-scripts";
import "../load-env";

const entries = {};

// scss files
const scssFiles = fg.sync(fg.convertPathToPattern(path.join(scssDir)) + "/*.{sc,sa}ss");

scssFiles.forEach((file) => {
  const fileName = path.parse(file).name;

  entries[fileName] = file;
});

console.log("=============== Build SASS ===============");

console.log([
  ...scssFiles.slice(0, 2),
  '..........',
  '..........',
  '..........',
  ...scssFiles.slice(scssFiles.length - 2),
]);

const scssConfig: Configuration = {
  mode: process.env.MODE as "production" | "none" | "development" || "production",
  devtool: process.env.MODE === "development" ? "inline-source-map" : false,
  entry: entries,
  output: {
    path: path.resolve(rootDir, "wwwroot", "Static", "styles"),
  },
  optimization: {
    splitChunks: false
  },
  module: {
    rules: [
      {
        test: /\.s[ac]ss$/i,
        use: [
          MiniCssExtractPlugin.loader,
          {
            loader: 'css-loader',
            options: {
              url: false
            }
          },
          {
            loader: "postcss-loader",
            options: {
              postcssOptions: {
                plugins: [
                  [
                    "autoprefixer",
                  ],
                ],
              },
            },
          },
          "sass-loader"
        ],
      },
      {
        test: /\.css$/i,
        use: [
          MiniCssExtractPlugin.loader,
          {
            loader: 'css-loader',
            options: {
              url: false
            }
          },
          {
            loader: "postcss-loader",
            options: {
              postcssOptions: {
                plugins: [
                  [
                    "autoprefixer",
                  ],
                ],
              },
            },
          },
        ],
      },
    ],
  },
  plugins: [
    new ProgressPlugin({
      percentBy: 'entries',
      handler(percentage, message, ...args) {
        process.stdout.write(`Building: ${(percentage * 100).toFixed(2)}% - ${message}\r`);
      }
    }),
    new RemoveEmptyScriptsPlugin(),
    new MiniCssExtractPlugin({
      filename: '[name].css',
    })
  ]
};

export default scssConfig;