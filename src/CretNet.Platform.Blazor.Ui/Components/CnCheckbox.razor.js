// The state between on and off: some of what the box stands for. There is no attribute for it.
export function mixed(input, on) {
    if (input) input.indeterminate = on;
}
