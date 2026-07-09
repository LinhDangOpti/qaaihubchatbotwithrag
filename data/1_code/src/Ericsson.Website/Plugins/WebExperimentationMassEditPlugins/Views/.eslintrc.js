module.exports = {
    extends: [
        'eslint:recommended',
        'plugin:@typescript-eslint/recommended',
        "plugin:react-hooks/recommended"
    ],
    parser: '@typescript-eslint/parser',
    parserOptions: {
        tsconfigRootDir: __dirname,
        project: ['./tsconfig.json'],
    },
    plugins: ['@typescript-eslint'],
    root: true,
    rules: {
        "comma-dangle": ["error", "always-multiline"],
        "semi": ["error", "always"]
    },
    ignorePatterns: [".eslintrc.js", 'webpack.config.js', 'dist/*']
};