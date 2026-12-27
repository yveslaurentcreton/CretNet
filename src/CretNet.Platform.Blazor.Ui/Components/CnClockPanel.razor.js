// The clock's one piece of browser knowledge: where the dial sits. Pointer
// events carry viewport coordinates, so C# needs the centre to turn them into
// an angle. It is read at every press: just after opening, the field may still
// move its clock, for example above itself when there is no room below. The
// dial keeps the pointer until it is released, also when that is beside it.
export function grab(dial, pointerId) {
    if (!dial?.isConnected) {
        return [];
    }
    try { dial.setPointerCapture(pointerId); } catch { /* released in the meantime */ }
    const rect = dial.getBoundingClientRect();
    return [rect.left + rect.width / 2, rect.top + rect.height / 2];
}
