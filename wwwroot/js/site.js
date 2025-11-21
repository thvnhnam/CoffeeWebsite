// Sử dụng event của Bootstrap modal để kích hoạt lại script mỗi khi mở
document.addEventListener('shown.bs.modal', function (event) {
    const modal = event.target;

    // Tìm các phần tử trong modal vừa mở
    const priceSpan = modal.querySelector("#price-value");
    const quantityInput = modal.querySelector("#quantityInput");
    const quantityHidden = modal.querySelector("#quantityHidden");
    const btnIncrease = modal.querySelector("#btnIncrease");
    const btnDecrease = modal.querySelector("#btnDecrease");

    // Nếu modal hiện tại không có form sản phẩm thì bỏ qua
    if (!priceSpan || !quantityInput) return;

    const price = parseInt(priceSpan.textContent.replace(/\D/g, "")) || 0;

    function updatePrice() {
        let qty = parseInt(quantityInput.value);
        if (isNaN(qty) || qty < 1) qty = 1;
        quantityInput.value = qty;
        quantityHidden.value = qty;
        const total = price * qty;
        priceSpan.textContent = total.toLocaleString("vi-VN");
    }

    btnIncrease.addEventListener("click", () => {
        quantityInput.value = parseInt(quantityInput.value) + 1;
        updatePrice();
    });

    btnDecrease.addEventListener("click", () => {
        if (parseInt(quantityInput.value) > 1) {
            quantityInput.value = parseInt(quantityInput.value) - 1;
            updatePrice();
        }
    });

    quantityInput.addEventListener("input", updatePrice);
});
