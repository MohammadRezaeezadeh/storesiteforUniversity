// Site JavaScript

$(document).ready(function() {
    // Add to cart AJAX
    $('form[action*="Cart/Add"]').on('submit', function(e) {
        e.preventDefault();
        var form = $(this);
        var btn = form.find('button[type="submit"]');
        var originalText = btn.html();

        btn.prop('disabled', true).html('<i class="bi bi-hourglass-split"></i>');

        $.ajax({
            url: form.attr('action'),
            type: 'POST',
            data: form.serialize(),
            headers: {
                'X-Requested-With': 'XMLHttpRequest'
            },
            success: function(response) {
                if (response.success) {
                    // Update cart count in navbar
                    var count = response.totalItems;
                    $('#cart-count').text(count).show();

                    // Show success feedback
                    btn.html('<i class="bi bi-check-lg"></i>');
                    setTimeout(function() {
                        btn.html(originalText).prop('disabled', false);
                    }, 1500);
                }
            },
            error: function() {
                btn.html(originalText).prop('disabled', false);
                form.submit(); // Fallback to normal submit
            }
        });
    });

    // Remove from cart AJAX
    $('form[action*="Cart/Remove"]').on('submit', function(e) {
        e.preventDefault();
        var form = $(this);

        $.ajax({
            url: form.attr('action'),
            type: 'POST',
            data: form.serialize(),
            headers: {
                'X-Requested-With': 'XMLHttpRequest'
            },
            success: function(response) {
                if (response.success) {
                    // Animate row removal
                    var row = form.closest('tr');
                    row.fadeOut(300, function() {
                        row.remove();
                        // Update total
                        updateCartTotal();
                        // Update count
                        var count = response.totalItems;
                        if (count === 0) {
                            $('#cart-count').hide();
                            location.reload(); // Show empty cart message
                        } else {
                            $('#cart-count').text(count);
                        }
                    });
                }
            },
            error: function() {
                form.submit();
            }
        });
    });

    // Update cart count on page load
    loadCartCount();
});

function loadCartCount() {
    // Check if we're on a page that needs the cart count
    $.ajax({
        url: '/Cart',
        type: 'GET',
        headers: {
            'X-Requested-With': 'XMLHttpRequest'
        },
        success: function(html) {
            // Parse cart page to get count
            var parser = new DOMParser();
            var doc = parser.parseFromString(html, 'text/html');
            var items = doc.querySelectorAll('.cart-table tbody tr');
            if (items.length > 0) {
                var total = 0;
                items.each(function() {
                    var qty = $(this).find('input[type="number"]').val();
                    total += parseInt(qty) || 0;
                });
                if (total > 0) {
                    $('#cart-count').text(total).show();
                }
            }
        }
    });
}

function updateCartTotal() {
    var total = 0;
    $('.cart-table tbody tr').each(function() {
        var price = parseInt($(this).find('.cart-subtotal').text().replace(/[^\d]/g, ''));
        if (!isNaN(price)) {
            total += price;
        }
    });
    $('.cart-total').text(formatNumber(total) + ' تومان');
}

function formatNumber(num) {
    return num.toString().replace(/\B(?=(\d{3})+(?!\d))/g, ',');
}
