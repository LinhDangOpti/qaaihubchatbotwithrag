import CryptoJS from "crypto-js";

interface PersistenceObjectConfigModel {
    passPhrase: string;
}

class PersistenceObject {
    passPhrase: string;

    /**
     * Initializes a new instance of the PersistenceObject class.
     *
     * @param {PersistenceObjectConfigModel} passPhrase - The pass phrase to be used for encryption and decryption.
     * @return {void}
     */
    constructor({
        passPhrase
    }: PersistenceObjectConfigModel) {
        this.passPhrase = passPhrase;
    }

    /**
     * Sets a value in local storage with the given key, encrypting it using AES encryption.
     *
     * @param {string} key - The key to set the value under in local storage.
     * @param {any} value - The value to set in local storage. If it is an object, it will be stringified before encryption.
     * @return {void} This function does not return anything.
     */
    set(key: string, value) {
        if (!key || !value) { return; }

        if (typeof value === "object") {
            value = JSON.stringify(value);
        }

        value = CryptoJS.AES.encrypt(value, this.passPhrase);
        this.setLocalStorage(key, value);
    }

    /**
     * Retrieves the value associated with the given key from local storage and decrypts it using AES encryption.
     * If the value is an object or array, it is parsed from a string representation.
     *
     * @param {string} key - The key used to retrieve the value from local storage.
     * @return {string | null | { [key: string]: any }} The decrypted value associated with the key, or null if the value is not found or cannot be decrypted.
     */
    get(key: string): string | null | { [key: string]: any } {
        const value = this.getLocalStorage(key);

        if (value !== null) {
            try {
                const decryptedBytes = CryptoJS.AES.decrypt(value, this.passPhrase);
                let plaintext = decryptedBytes.toString(CryptoJS.enc.Utf8);

                if (!plaintext) {
                    return null;
                }

                // assume it is an object/array that has been stringified
                if (plaintext[0] === "{" || plaintext[0] === "[") {
                    plaintext = JSON.parse(plaintext);
                }

                return plaintext;
            } catch (ex) {
                // Decryption can throw exception here.
                return null;
            }
        }

        return null;
    }

    /**
     * Sets a value in the local storage with the given name.
     *
     * @param {string} name - The name to set the value under in the local storage.
     * @param {string} value - The value to set in the local storage.
     */
    setLocalStorage(name: string, value: string) {
        localStorage.setItem(name, value);
    }

    /**
     * Retrieves the value associated with the given key from local storage.
     *
     * @param {string} cname - The key used to retrieve the value from local storage.
     * @return {string | null} The value associated with the key, or null if the value is not found.
     */
    getLocalStorage(cname: string) {
        return localStorage.getItem(cname);
    }
}

export default PersistenceObject;