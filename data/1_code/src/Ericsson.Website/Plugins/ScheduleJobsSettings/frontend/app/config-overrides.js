const MiniCssExtractPlugin = require("mini-css-extract-plugin");
module.exports = function override(config, env) {
    //do stuff with the webpack config...
    return {
        ...config,
        plugins: [
            new MiniCssExtractPlugin({
                // Options similar to the same options in webpackOptions.output
                // both options are optional
                filename: "[name].bundle.css",
                chunkFilename: "[id].css",
            }),
        ],
        output: {
            filename: "./[name].bundle.js",
        },

    };
}