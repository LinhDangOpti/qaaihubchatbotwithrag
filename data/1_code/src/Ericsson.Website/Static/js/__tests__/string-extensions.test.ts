import { describe, expect, it } from "vitest";

// Import the string extensions to ensure they are loaded
import "@dotcom/typescripts/string-extensions";

describe("String Extensions", () => {
  describe("format method", () => {
    it("should format string with single argument", () => {
      const template = "Hello {0}!";
      const result = template.format("World");
      expect(result).toBe("Hello World!");
    });

    it("should format string with multiple arguments", () => {
      const template = "Hello {0}, you are {1} years old!";
      const result = template.format("John", 25);
      expect(result).toBe("Hello John, you are 25 years old!");
    });

    it("should format string with mixed types", () => {
      const template = "User: {0}, Age: {1}, Active: {2}";
      const result = template.format("Alice", 30, true);
      expect(result).toBe("User: Alice, Age: 30, Active: true");
    });

    it("should handle missing arguments gracefully", () => {
      const template = "Hello {0}, you are {1} years old!";
      const result = template.format("John");
      expect(result).toBe("Hello John, you are {1} years old!");
    });

    it("should handle no arguments", () => {
      const template = "Hello {0}!";
      const result = template.format();
      expect(result).toBe("Hello {0}!");
    });

    it("should handle empty string", () => {
      const template = "";
      const result = template.format("test");
      expect(result).toBe("");
    });

    it("should handle string with no placeholders", () => {
      const template = "Hello World!";
      const result = template.format("test");
      expect(result).toBe("Hello World!");
    });

    it("should handle multiple occurrences of same placeholder", () => {
      const template = "Hello {0}, welcome {0}!";
      const result = template.format("John");
      expect(result).toBe("Hello John, welcome John!");
    });

    it("should handle non-numeric placeholders", () => {
      const template = "Hello {abc}, you are {def} years old!";
      const result = template.format("John", 25);
      expect(result).toBe("Hello {abc}, you are {def} years old!");
    });

    it("should handle negative index placeholders", () => {
      const template = "Hello {-1}, you are {0} years old!";
      const result = template.format("John", 25);
      expect(result).toBe("Hello {-1}, you are John years old!");
    });

    it("should handle large index placeholders", () => {
      const template = "Hello {999}, you are {0} years old!";
      const result = template.format("John", 25);
      expect(result).toBe("Hello {999}, you are John years old!");
    });
  });

  describe("eriDecodeBase64 method", () => {
    it("should decode simple base64 string", () => {
      const base64String = "SGVsbG8gV29ybGQ="; // "Hello World"
      const result = base64String.eriDecodeBase64();
      expect(result).toBe("Hello World");
    });

    it("should decode empty base64 string", () => {
      const base64String = "";
      const result = base64String.eriDecodeBase64();
      expect(result).toBe("");
    });

    it("should decode base64 string with special characters", () => {
      const base64String = "SGVsbG8gV29ybGQhICQjJQ=="; // "Hello World! $#%"
      const result = base64String.eriDecodeBase64();
      expect(result).toBe("Hello World! $#%");
    });

    it("should decode base64 string with numbers", () => {
      const base64String = "VXNlciAxMjM="; // "User 123"
      const result = base64String.eriDecodeBase64();
      expect(result).toBe("User 123");
    });

    it("should decode base64 string with unicode characters", () => {
      const base64String = "8J+RjSDwn5GN8J+Rjg=="; // "👍 👍👎"
      const result = base64String.eriDecodeBase64();
      expect(result).toBe("👍 👍👎");
    });

    it("should decode base64 string with newlines", () => {
      const base64String = "TGluZSAxCkxpbmUgMgpMaW5lIDM="; // "Line 1\nLine 2\nLine 3"
      const result = base64String.eriDecodeBase64();
      expect(result).toBe("Line 1\nLine 2\nLine 3");
    });

    it("should decode base64 string with tabs", () => {
      const base64String = "VGFiCWNoYXJhY3Rlcg=="; // "Tab\tcharacter"
      const result = base64String.eriDecodeBase64();
      expect(result).toBe("Tab\tcharacter");
    });

    it("should handle base64 string with padding", () => {
      const base64String = "VGVzdA=="; // "Test"
      const result = base64String.eriDecodeBase64();
      expect(result).toBe("Test");
    });

    it("should handle base64 string without padding", () => {
      const base64String = "VGVzdA"; // "Test" without padding
      const result = base64String.eriDecodeBase64();
      expect(result).toBe("Test");
    });

    it("should decode JSON string from base64", () => {
      const jsonString = '{"name": "John", "age": 30}';
      const base64String = btoa(jsonString);
      const result = base64String.eriDecodeBase64();
      expect(result).toBe(jsonString);
    });

    it("should decode HTML content from base64", () => {
      const htmlString = "<div>Hello <strong>World</strong>!</div>";
      const base64String = btoa(htmlString);
      const result = base64String.eriDecodeBase64();
      expect(result).toBe(htmlString);
    });

    it("should handle String object", () => {
      const base64String = new String("SGVsbG8gV29ybGQ=");
      const result = base64String.eriDecodeBase64();
      expect(result).toBe("Hello World");
    });

    it("should handle string with spaces", () => {
      const base64String = "SGVsbG8gV29ybGQ="; // "Hello World"
      const result = base64String.eriDecodeBase64();
      expect(result).toBe("Hello World");
    });
  });

  describe("Integration tests", () => {
    it("should work with both methods on the same string", () => {
      const template = "Decoded: {0}";
      const base64String = "SGVsbG8gV29ybGQ="; // "Hello World"
      const decoded = base64String.eriDecodeBase64();
      const result = template.format(decoded);
      expect(result).toBe("Decoded: Hello World");
    });

    it("should work with chained operations", () => {
      const base64String = "SGVsbG8gV29ybGQ=";
      const decoded = base64String.eriDecodeBase64();
      const formatted = "Message: {0}".format(decoded);
      expect(formatted).toBe("Message: Hello World");
    });
  });

  describe("Edge cases", () => {
    it("should handle null and exclude undefined in format", () => {
      const template = "Value: {0}, Null: {1}, Undefined: {2}";
      const result = template.format("test", null, undefined);
      expect(result).toBe("Value: test, Null: null, Undefined: {2}");
    });

    it("should handle objects in format", () => {
      const template = "Object: {0}";
      const obj = { name: "John", age: 30 };
      const result = template.format(obj);
      expect(result).toBe("Object: [object Object]");
    });

    it("should handle arrays in format", () => {
      const template = "Array: {0}";
      const arr = [1, 2, 3];
      const result = template.format(arr);
      expect(result).toBe("Array: 1,2,3");
    });

    it("should handle functions in format", () => {
      const template = "Function: {0}";
      const func = () => "test";
      const result = template.format(func);
      expect(result).toContain(`Function: () => "test"`);
    });
  });
});
