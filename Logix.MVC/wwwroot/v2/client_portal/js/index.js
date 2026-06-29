$(document).ready(function(){
  
  function toggleFullscreen(elem) {
    elem = elem || document.documentElement;
    if (!document.fullscreenElement && !document.mozFullScreenElement &&
      !document.webkitFullscreenElement && !document.msFullscreenElement) {
      if (elem.requestFullscreen) {
        elem.requestFullscreen();
      } else if (elem.msRequestFullscreen) {
        elem.msRequestFullscreen();
      } else if (elem.mozRequestFullScreen) {
        elem.mozRequestFullScreen();
      } else if (elem.webkitRequestFullscreen) {
        elem.webkitRequestFullscreen(Element.ALLOW_KEYBOARD_INPUT);
      }
    } else {
      if (document.exitFullscreen) {
        document.exitFullscreen();
      } else if (document.msExitFullscreen) {
        document.msExitFullscreen();
      } else if (document.mozCancelFullScreen) {
        document.mozCancelFullScreen();
      } else if (document.webkitExitFullscreen) {
        document.webkitExitFullscreen();
      }
    }
  }
  
  document.getElementById('fullscreen-button').addEventListener('click', function() {
    toggleFullscreen();
  });

    $(window).on('scroll' , function(){

        var sc = $(window).scrollTop();

        if( sc > 200){
            $('.up').fadeIn().css('display', 'flex');
        }else{
            $('.up').fadeOut();
        }

        $('.up').click(function(){
            window.scrollTo(0, 0)
        })

    })

    $('.steps .step').click(function(){
      $(this).addClass('active')
      $(this).siblings().removeClass('active')
  })

  $('#dark-mode').click(function(){
    if ($(':root').attr('dark') === 'false') {
      localStorage.setItem('dark', 'true');
    }else{
      localStorage.setItem('dark', 'false');
    }

    $(':root').attr('dark', localStorage.getItem('dark'))
  })

  $('.ar-lang').click(function(){
    $(':root').attr('dir', 'ltr')
  })

  $('.en-lang').click(function(){
    $(':root').attr('dir', 'rtl')
  })

  $('.change-lang').click(function(){
    if ($(':root').attr('dir') === 'rtl') {
      $(':root').attr('dir', 'ltr')
    } else {
      $(':root').attr('dir', 'rtl')
    }
  })

  $('.show-pass').click(function(){
    if($(this).parent().children('input').attr('type') == 'password'){
      $(this).parent().children('input').attr('type', 'text')
    }else{
      $(this).parent().children('input').attr('type', 'password')
    }
  })
})

let nCount = selector => {
    $(selector).each(function () {
      $(this)
        .animate({
          Counter: $(this).text()
        }, {
          // A string or number determining how long the animation will run.
          duration: 2000,
          // A string indicating which easing function to use for the transition.
          easing: "swing",
          /**
           * A function to be called for each animated property of each animated element. 
           * This function provides an opportunity to
           *  modify the Tween object to change the value of the property before it is set.
           */
          step: function (value) {
            $(this).text(Math.ceil(value));
          }
        });
    });
  };

  if ($(".numbers")[0]){
    let o = 0;
    let p = 0;
    
    let oTop = $(".numbers").offset().top - window.innerHeight;
    if (o == 0 && $(window).scrollTop() >= oTop) {
      o++;
      nCount(".num");
    }
    $(window).scroll(function () {
      // The .offset() method allows us to retrieve the current position of an element  relative to the document
      let oTop = $(".numbers").offset().top - window.innerHeight;
      if (o == 0 && $(window).scrollTop() >= oTop) {
        o++;
        nCount(".num");
      }


      if ($(".numbers-2")[0]){
        let pTop = $(".numbers-2").offset().top - window.innerHeight;
        if (p == 0 && $(window).scrollTop() >= pTop) {
          p++;
          nCount(".num");
        }
      }
    });
  }