$(document).ready(function(){
    $('.owl-carousel').owlCarousel({
        loop:true,
        margin:10,
        items:1
    })

    $('.next').click(function() {
        $('.owl-carousel').trigger('next.owl.carousel', [500]);
    })

    $('.prev').click(function() {
        $('.owl-carousel').trigger('prev.owl.carousel', [500]);
    })
})