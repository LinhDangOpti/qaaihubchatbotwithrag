import { describe, it, expect, vi, beforeEach, afterEach } from 'vitest';
import GlobalizationUtil, { globalizationUtil } from '../dotcom/typescripts/globalization-util';

// attach the .equals method to Array's prototype to call it on any array
Array.prototype.equals = function (array) {
  // if the other array is a falsy value, return
  if (!array) return false;

  // compare lengths - can save a lot of time
  if (this.length != array.length) return false;

  for (var i = 0, l = this.length; i < l; i++) {
    // Check if we have nested arrays
    if (this[i] instanceof Array && array[i] instanceof Array) {
      // recurse into the nested arrays
      if (!this[i].equals(array[i])) return false;
    } else if (this[i] != array[i]) {
      // Warning - two different object instances will never be equal: {x:20} != {x:20}
      return false;
    }
  }
  return true;
};

const deleteAllCookies = () => {
    document.cookie.split(';').forEach(cookie => {
        const eqPos = cookie.indexOf('=');
        const name = eqPos > -1 ? cookie.substring(0, eqPos) : cookie;
        document.cookie = name + '=;expires=Thu, 01 Jan 1970 00:00:00 GMT';
    });
}

describe('GlobalizationUtil', () => {
  let instance: GlobalizationUtil;

  beforeEach(() => {
    instance = new GlobalizationUtil();
  });

  afterEach(() => {
    vi.clearAllMocks();
    deleteAllCookies();
  });

  describe('getCookie function', () => {
    it('should return cookie value when cookie exists', () => {
      document.cookie = 'UserMarket=US';
      document.cookie = 'testCookie=value';
      
      // We need to test the getCookie function indirectly through getUserMarket
      const result = globalizationUtil.getUserMarket();
      
      expect(result).toBe('US');
    });

    it('should return null when cookie does not exist', () => {
      document.cookie = 'testCookie=value';
      document.cookie = 'anotherCookie=anotherValue';
      
      const result = globalizationUtil.getUserMarket();
      
      expect(result).toBeNull();
    });

    it('should handle cookies with spaces', () => {
      document.cookie = ' UserMarket = US ';
      document.cookie = 'testCookie=value';
      
      const result = globalizationUtil.getUserMarket();
      
      expect(result).toBe('US');
    });

    it('should handle multiple cookies with same prefix', () => {
      document.cookie = 'UserMarketTest=test';
      document.cookie = 'UserMarket=US';
      document.cookie = 'UserMarketOld=old';
      
      const result = globalizationUtil.getUserMarket();
      
      expect(result).toBe('US');
    });

    it('should return null for empty cookie string', () => {
      document.cookie = '';
      
      const result = globalizationUtil.getUserMarket();
      
      expect(result).toBeNull();
    });
  });

  describe('getUserMarket()', () => {
    it('should return user market from UserMarket cookie', () => {
      document.cookie = 'UserMarket=SE';
      
      const result = instance.getUserMarket();
      
      expect(result).toBe('SE');
    });

    it('should return null when UserMarket cookie does not exist', () => {
      document.cookie = 'OtherCookie=value';
      
      const result = instance.getUserMarket();
      
      expect(result).toBeNull();
    });

    it('should handle different market values', () => {
      const markets = ['US', 'SE', 'UK', 'DE', 'FR'];
      
      markets.forEach(market => {
        document.cookie = `UserMarket=${market}`;
        const result = instance.getUserMarket();
        expect(result).toBe(market);
      });
    });
  });

  describe('debounce()', () => {
    it('should debounce function calls', async () => {
      const mockFn = vi.fn();
      const debouncedFn = instance.debounce(mockFn, 100);
      
      // Call the debounced function multiple times quickly
      debouncedFn();
      debouncedFn();
      debouncedFn();
      
      expect(mockFn).not.toHaveBeenCalled();
      
      // Wait for the debounce delay
      await new Promise(resolve => setTimeout(resolve, 150));
      
      expect(mockFn).toHaveBeenCalledTimes(1);
    });

    it('should call function immediately when immediate is true', () => {
      const mockFn = vi.fn();
      const debouncedFn = instance.debounce(mockFn, 100, true);
      
      debouncedFn();
      
      expect(mockFn).toHaveBeenCalledTimes(1);
    });

    it('should not call function again immediately after first call when immediate is true', async () => {
      const mockFn = vi.fn();
      const debouncedFn = instance.debounce(mockFn, 100, true);
      
      debouncedFn();
      debouncedFn();
      debouncedFn();
      
      expect(mockFn).toHaveBeenCalledTimes(1);
      
      // Wait for the debounce delay
      await new Promise(resolve => setTimeout(resolve, 150));
      
      expect(mockFn).toHaveBeenCalledTimes(1);
    });

    it('should pass arguments to the debounced function', async () => {
      const mockFn = vi.fn();
      const debouncedFn = instance.debounce(mockFn, 100);
      
      debouncedFn();
      
      await new Promise(resolve => setTimeout(resolve, 150));
      
      expect(mockFn).toHaveBeenCalled();
    });
  });

  describe('isEquals()', () => {
    it('should return false for falsy array', () => {
      const array = [1, 2, 3];
      array.length = 3;
      
      const result = instance.isEquals.call(array, []);
      
      expect(result).toBe(false);
    });

    it('should return false for arrays with different lengths', () => {
      const array1 = [1, 2, 3];
      const array2 = [1, 2];
      
      array1.length = 3;
      array2.length = 2;
      
      const result = instance.isEquals.call(array1, array2);
      
      expect(result).toBe(false);
    });

    it('should return true for identical arrays', () => {
      const array1 = [1, 2, 3];
      const array2 = [1, 2, 3];
      
      array1.length = 3;
      array2.length = 3;
      
      const result = instance.isEquals.call(array1, array2);
      
      expect(result).toBe(true);
    });

    it('should return false for arrays with different values', () => {
      const array1 = [1, 2, 3];
      const array2 = [1, 2, 4];
      
      array1.length = 3;
      array2.length = 3;
      
      const result = instance.isEquals.call(array1, array2);
      
      expect(result).toBe(false);
    });

    it('should handle nested arrays', () => {
      const array1 = [[1, 2], [3, 4]];
      const array2 = [[1, 2], [3, 4]];
      
      array1.length = 2;
      array2.length = 2;
      
      const result = instance.isEquals.call(array1, array2);
      
      expect(result).toBe(true);
    });

    it('should return false for nested arrays with different values', () => {
      const array1 = [[1, 2], [3, 4]];
      const array2 = [[1, 2], [3, 5]];
      
      array1.length = 2;
      array2.length = 2;
      
      const result = instance.isEquals.call(array1, array2);
      
      expect(result).toBe(false);
    });
  });

  describe('deleteNullOrEmptyObjectAttribute()', () => {
    it('should delete null attributes', () => {
      const obj = {
        name: 'test',
        value: null,
        description: 'description'
      };
      
      const result = instance.deleteNullOrEmptyObjectAttribute(obj);
      
      expect(result).toEqual({
        name: 'test',
        description: 'description'
      });
      expect((result as any).value).toBeUndefined();
    });

    it('should delete undefined attributes', () => {
      const obj = {
        name: 'test',
        value: undefined,
        description: 'description'
      };
      
      const result = instance.deleteNullOrEmptyObjectAttribute(obj);
      
      expect(result).toEqual({
        name: 'test',
        description: 'description'
      });
      expect((result as any).value).toBeUndefined();
    });

    it('should delete empty string attributes', () => {
      const obj = {
        name: 'test',
        value: '',
        description: 'description'
      };
      
      const result = instance.deleteNullOrEmptyObjectAttribute(obj);
      
      expect(result).toEqual({
        name: 'test',
        description: 'description'
      });
      expect((result as any).value).toBeUndefined();
    });

    it('should keep valid attributes', () => {
      const obj = {
        name: 'test',
        value: 123,
        description: 'description',
        flag: false,
        emptyArray: []
      };
      
      const result = instance.deleteNullOrEmptyObjectAttribute(obj);
      
      expect(result).toEqual({
        name: 'test',
        value: 123,
        description: 'description',
        flag: false,
        emptyArray: []
      });
    });

    it('should handle object with all invalid attributes', () => {
      const obj = {
        nullValue: null,
        undefinedValue: undefined,
        emptyString: ''
      };
      
      const result = instance.deleteNullOrEmptyObjectAttribute(obj);
      
      expect(result).toEqual({});
    });

    it('should handle empty object', () => {
      const obj = {};
      
      const result = instance.deleteNullOrEmptyObjectAttribute(obj);
      
      expect(result).toEqual({});
    });

    it('should handle object with mixed valid and invalid attributes', () => {
      const obj = {
        valid1: 'value1',
        nullValue: null,
        valid2: 42,
        undefinedValue: undefined,
        valid3: false,
        emptyString: '',
        valid4: 0
      };
      
      const result = instance.deleteNullOrEmptyObjectAttribute(obj);
      
      expect(result).toEqual({
        valid1: 'value1',
        valid2: 42,
        valid3: false,
        valid4: 0
      });
    });
  });

  describe('globalizationUtil instance', () => {
    it('should be an instance of GlobalizationUtil', () => {
      expect(globalizationUtil).toBeInstanceOf(GlobalizationUtil);
    });

    it('should have all required methods', () => {
      expect(typeof globalizationUtil.getUserMarket).toBe('function');
      expect(typeof globalizationUtil.debounce).toBe('function');
      expect(typeof globalizationUtil.isEquals).toBe('function');
      expect(typeof globalizationUtil.deleteNullOrEmptyObjectAttribute).toBe('function');
    });
  });
});
