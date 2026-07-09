async function handleFetchResponse(response) {
    if (!response.ok) {
        const bodyText = await response.text();
        return {
            isSuccess: false,
            message: bodyText,
        };
    }

    const contentType = response.headers.get('content-type');
    if (!contentType || !contentType.includes('application/json')) {
        throw new TypeError('Oops, we haven\'t got JSON!');
    }

    return response.json();
}

export function getByIdAsync(id) {
    return fetch(`/HostnameMapping/get/${id}`, { method: 'GET' })
        .then(handleFetchResponse);
}

export function getAllAsync() {
    return fetch('/HostnameMapping/get', { method: 'GET' })
        .then(handleFetchResponse);
}

export function addAsync(data) {
    return fetch('/HostnameMapping/post', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
        },
        body: JSON.stringify(data),
    })
        .then(handleFetchResponse);
}

export function updateAsync(data) {
    return fetch('/HostnameMapping/put', {
        method: 'PUT',
        headers: {
            'Content-Type': 'application/json',
        },
        body: JSON.stringify(data),
    })
        .then(handleFetchResponse);
}

export function deleteAsync(id) {
    return fetch(`/HostnameMapping/delete/${id}`, {
        method: 'DELETE',
        headers: {
            'Content-Type': 'application/json',
        },
    })
        .then(handleFetchResponse);
}