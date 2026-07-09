import { describe, it, expect, vi, beforeEach, afterEach, beforeAll, afterAll } from "vitest";
import applicationListService from '@dotcom/typescripts/application-list-service';

// Mock dependencies
vi.mock('@handlebars/businessportal/customerservicerequests.hbs', () => ({
  default: vi.fn((data) => `<div class="mocked-template">
    <table class="eds-table striped">
      <thead>
          <tr>
              <th>CSR Number</th>
              <th>Company</th>
              <th>Subject</th>
              <th>Status</th>
              <th>Remedy Provided Date</th>
              <th>Formal Answer Provided Date</th>
          </tr>
      </thead>
      <tbody>
        ${data.Items.map((item: any) => `
          <tr>
            <td>${item.CsrNo}</td>
            <td>${item.StpName}</td>
            <td>${item.Slogan}</td>
            <td>${item.StatusText}</td>
            <td>${item.RemedyProv}</td>
            <td>${item.SolProv}</td>
          </tr>
        `).join('')}
      </tbody>
    </table>
  </div>`)
}));

vi.mock('@dotcom/typescripts/application-list-service', () => ({
  default: {
    loadDataAsync: vi.fn()
  }
}));

vi.mock('../dotcom/typescripts/helpers/apiEndpoints', () => ({
  CUSTOMER_SERVICE_REQUESTS_MANAGER: '/test-api-endpoint'
}));

const sampleToolList = {
  ToolList: [{ 
    LinkTitle: "CSR Online", 
    DisplayType: "New" 
  }],
};
const successResponse = {
  Result: true,
  Data: {
    EvCompcsrList: { 
      Items: [{ 
        CsrNo: "11111", 
        StpName: "Stp111",
      }] },
    EvMycsrList: { 
      Items: [{ 
        CsrNo: "222", 
        StpName: "Stp222", 
      }] },
  },
};
const failResponse = { 
  Result: false,
  Data: {},
};
global.fetch = vi.fn();

describe("CustomerServiceRequestsManager", () => {
  let csrManager: any;

  beforeAll(() => {
    document.body.innerHTML = `
      <div class="service-request">
        <div class="myCsrs-data"></div>
        <div class="companyCsrs-data"></div>
        <div class="preloader"></div>
        <div class="Api__Status hidden"></div>
        <div id="tabs" class="hidden"></div>
        <div id="first" class="hidden"></div>
        <div id="second" class="hidden"></div>
        <button class="see-all hidden">See all</button>
      </div>
    `;
  });

  beforeEach(async () => {

    vi.spyOn(applicationListService, "loadDataAsync").mockResolvedValue(sampleToolList);

    global.fetch = vi.fn().mockResolvedValue({
      json: () => Promise.resolve(successResponse),
    });

    const module = await import('../dotcom/typescripts/customer-service-requests-manager');
    csrManager = module.default;
  });

  afterEach(() => {
    vi.clearAllMocks();
  });

  afterAll(() => {
    document.body.innerHTML = '';
  });

  it("should fetch customer service data", async () => {
    const data = await csrManager.fetchCustomerService();

    expect(global.fetch).toHaveBeenCalledWith("/test-api-endpoint");
    expect(data).toEqual(successResponse);
  });

  it("renderCustomerService() should render customer service data", () => {
    csrManager.renderCustomerService(successResponse);

    expect(document.querySelector(".myCsrs-data table tbody td:first-child")?.innerHTML).toBe(`222`);
    expect(document.querySelector(".myCsrs-data table tbody td:nth-child(2)")?.innerHTML).toBe(`Stp222`);
    expect(document.querySelector(".companyCsrs-data table tbody td:first-child")?.innerHTML).toBe(`11111`);
    expect(document.querySelector(".companyCsrs-data table tbody td:nth-child(2)")?.innerHTML).toBe(`Stp111`);
    
  });

  it("should show a message if the data is invalid", () => {
    const spy = vi.spyOn(csrManager, "showMessage");
    csrManager.hasCrsAccess = true;
    csrManager.showMessageForDataInvalid(failResponse);

    expect(spy).toHaveBeenCalled();
  });

  it("check if user has access // true", async () => {
    const spy = vi.spyOn(csrManager, "fetchAndRenderCustomerService");

    await csrManager.checkCsrAccess();

    expect(csrManager.hasCrsAccess).toBe(true);
    expect(csrManager.openInNewTab).toBe(true);
    expect(spy).toHaveBeenCalled();
  });

  it("check on tabs", () => {
    csrManager.showAreas();

    expect(document.querySelector("#tabs")?.classList.contains("hidden")).toBe(false);
    expect(document.querySelector("#first")?.classList.contains("hidden")).toBe(false);
    expect(document.querySelector("#second")?.classList.contains("hidden")).toBe(false);
  });

  it("should show errow message when fail", () => {
    csrManager.hasCrsAccess = true;
    csrManager.handleCustomerServiceError();
    expect(document.querySelector(".Api__Status")?.classList.contains("hidden")).toBe(false);
  });

  it("should hide preloader before load", () => {
    csrManager.hidePreloader();
    expect(document.querySelector(".preloader")?.classList.contains("hidden")).toBe(true);
  });
});
