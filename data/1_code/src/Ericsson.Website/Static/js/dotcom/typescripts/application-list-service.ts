interface ApplicationListService {
  loadDataAsync: () => Promise<any>;
}

const applicationListService: ApplicationListService = {
  /**
   * Asynchronously loads data from the server. If data is already being loaded,
   * returns the existing promise. Otherwise, sends a GET request to the server
   * and returns a promise that resolves with the fetched data. If the fetch
   * operation fails, logs the error and returns a promise that resolves with a
   * copy of the current state data.
   *
   * @return {Promise<any>} A promise that resolves with the fetched data or a
   * copy of the current state data.
   */
  loadDataAsync() {
    const state = {
      loadingPromise: null as Promise<any> | null,
      data: {
        ToolList: [],
        LastVisitedApplicationData: null,
      },
    };

    if (state.loadingPromise) {
      return state.loadingPromise;
    }

    const ajaxOptions = {
      url: "/api/portal/applicationList",
      type: "GET",
      dataType: 'json',
    };

    state.loadingPromise = new Promise((resolve, reject) => {
      fetch(ajaxOptions.url)
        .then((response) => response.json())
        .then((data) => {
          resolve(data);
        })
        .catch((error) => {
          console.log(error);
          resolve({ ...state.data });
        });
    });

    return state.loadingPromise;
  },
};

export default applicationListService;
