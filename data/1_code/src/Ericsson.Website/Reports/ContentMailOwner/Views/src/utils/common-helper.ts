export const delayTime = (miliseconds: number) => {
    return new Promise((r) => {
        setTimeout(() => {
            r(true)
        }, miliseconds);
    })
}