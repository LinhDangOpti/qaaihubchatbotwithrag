module.exports = {
    'env': {
        'browser': true,
        'commonjs': true,
        'es2021': true,
        "node": true,
    },
    'extends': 'eslint:recommended',
    'parserOptions': {
        'ecmaVersion': 'latest',
        "sourceType": "module",
    },
    'rules': {
        'indent': [
            'error',
            2,
        ],
        // 'linebreak-style': [
        //     'error',
        //     'windows',
        // ],
        // 'quotes': [
        //     'error',
        //     'single',
        // ],
        'semi': [
            'error',
            'always',
        ],
        'comma-dangle': ['error', 'always-multiline'],
        'no-unused-vars': 0,
        'no-use-before-define': ['error', {
            'functions': false,
        }],
    },
    'globals': {
        '$': true,
        'define': true,
        'requirejs': true,
    },
    "ignorePatterns": ["**/vendor/*.js"],
};
