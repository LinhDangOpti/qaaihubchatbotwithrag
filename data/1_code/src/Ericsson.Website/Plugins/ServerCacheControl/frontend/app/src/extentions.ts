
export const delay = (time = 500) => {
    return new Promise(r => {
        setTimeout(() => {
            r(true)
        }, time);
    })
}
