$(document).ready(function () {
    ShowCount();
    $('body').on('click', '.btnAddToCart', function (e) {
        e.preventDefault();
        var id = $(this).data('id');
        let quantity = 1;
        //quantity = parseInt(quantity);
     
        $.ajax({
            url: '/shoppingcart/addtocart',
            type: 'POST',
            data: { id: id},
            success: function (response) {
                // Handle success response
                if (response.Success) {
                    $('#checkout_items').html(response.Count);
                    
                }
            },
            error: function (xhr, status, error) {
                // Handle error response
                console.error(error);
                alert('Có lỗi xảy ra khi thêm vào giỏ hàng');
            }
        });
    });

    $('body').on('click', '.btnDelete', function (e) {
        e.preventDefault();
        var id = $(this).data("id");
        var conf = confirm('Bạn có muốn xoá sản phẩm này khỏi giỏ hàng?');
        if (conf) {
            $.ajax({
                url: '/shoppingcart/Delete', // <-- URL chuẩn
                type: 'POST',
                data: { id: id },
                success: function (rs) {
                    
                    if (rs.Success) {
                        $('#checkout_items').html(rs.Count);
                        /*$('#trow_' + id).remove();*/
                        LoadCart();
                      
                    } else {
                        alert('Không thể xoá, vui lòng thử lại!');
                    }
                },
                error: function () {
                    alert('Đã xảy ra lỗi, vui lòng thử lại sau!');
                }
            });
        }
    });
    $('body').on('click', '.btnDeleteAll', function (e) {
        e.preventDefault();
        var conf = confirm('Bạn có chắc muốn xóa tất cả sản phẩm khỏi giỏ hàng?');
        if (conf == true) {
            DeleteAll();
        }
    });
});

function ShowCount() {
    $.ajax({
        url: '/shoppingcart/ShowCount',
        type: 'GET',
        
        success: function (response) {
            // Handle success response
            $('#checkout_items').html(response.Count);
        },
      
    });
}

function DeleteAll() {
    $.ajax({
        url: '/shoppingcart/DeleteAll',
        type: 'POST',

        success: function (response) {
            // Handle success response
            if(response.Success) {
                
                LoadCart();
               
            }
        },

    });
}
function LoadCart() {
    $.ajax({
        url: '/shoppingcart/Partial_Item_Cart',
        type: 'GET',

        success: function (response) {
            // Handle success response
            $('#load-data').html(response);
        },

    });
}