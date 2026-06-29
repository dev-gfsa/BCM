$(document).ready(function(){
    $(':root').attr('dark', localStorage.getItem('dark'))

    $('#staticBackdrop').modal('show');
    
    $('.ar-lang').click(function(){
      $(':root').attr('dir', 'ltr')
    })

    $('.en-lang').click(function(){
      $(':root').attr('dir', 'rtl')
    })

    var degree = 0;
    $('.wide-icon').click(function(){
        degree += 180;
        $(this).css('transform', `rotate(${degree}deg)`)
        $('body').toggleClass('wide-sidebar');
        $('body').toggleClass('collapse-sidebar');
    })

    $('#menu-toggle').click(function(){
        $('#menu-toggle-icon').toggleClass('fa-xmark').toggleClass('fa-bars');
        $('#nav-pills').slideToggle(0);
    })

    $('.nav-item').mouseenter(function(){
        console.log('success');
    })

    $('.show-btn').click(function(){
        $('.benefits-container .shown').toggleClass('hide')
        $('.benefits-container .hidden').toggleClass('hide')
        $('.hide-btn').toggleClass('hide')
    })

    $('.hide-btn').click(function(){
        $('.benefits-container .shown').toggleClass('hide')
        $('.benefits-container .hidden').toggleClass('hide')
        $(this).toggleClass('hide')
    })

    $('.employees-more').click(function(){
        $('.hidden-inputs').slideToggle().css('display', 'flex');
    })

    $('.new-employee').click(function(){
        $('.hidden-inputs').slideToggle().css('display', 'flex');
    })

    $('#date').click(function(){
        $(this).focus();
    })

    $('.steps .step').click(function(){
        $(this).addClass('active')
        $(this).siblings().removeClass('active')
    })

    
    $('.multi-forms .form-title').click(function(){
      $(this).addClass('active')
      $(this).siblings().removeClass('active')
      $(`.forms .${$(this).attr('data-target')}`).css('display', 'block')
      $(`.forms .${$(this).attr('data-target')}`).siblings().css('display', 'none')
    })

    $('.sales .multi-forms .form-title').click(function(){
      let color = $(this).css('stopColor')
      $(this).siblings().css('backgroundColor', 'transparent')
      $(this).css('backgroundColor', color)
    })

    $('.sales .multi-forms .form-title.active').click()
    
    $('.models-multi-forms .form-title').click(function(){
      $(this).addClass('active')
      $(this).siblings().removeClass('active')
      $(`.forms .${$(this).attr('data-target')}`).css('display', 'flex')
      $(`.forms .${$(this).attr('data-target')}`).siblings().css('display', 'none')
    })

    $('.sales .pay').click(function(){
      $('#salesModal').modal('show');
    })

    $('#dark-mode').click(function(){
      if ($(':root').attr('dark') === 'false') {
        localStorage.setItem('dark', 'true');
      }else{
        localStorage.setItem('dark', 'false');
      }

      $(':root').attr('dark', localStorage.getItem('dark'))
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
        nCount("p.num");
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
    