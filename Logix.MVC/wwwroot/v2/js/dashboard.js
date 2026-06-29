$(document).ready(function(){

  $('#add-doc').click(function(){
    $('#doc-modal').modal('show');
  })

  $('.modal.fade').addClass('hide').removeClass('fade')
  $('body').addClass('collapse-sidebar')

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

  $('.show-btn').click(function(){
      $(this).parents('.widget-box').find('.shown').toggleClass('hide')
      $(this).parents('.widget-box').find('.hidden').toggleClass('hide')
      $(this).parents('.widget-box').find('.hide-btn').toggleClass('hide')
  })

  $('.hide-btn').click(function(){
      $(this).parents('.widget-box').find('.shown').toggleClass('hide')
      $(this).parents('.widget-box').find('.hidden').toggleClass('hide')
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
  
  
    $('.models-multi-forms .form-title').click(function () {
        $(this).addClass('active')
        $(this).siblings().removeClass('active')
        $(`.forms .${$(this).attr('data-target')}`).css('display', 'flex')
        $(`.forms .${$(this).attr('data-target')}`).siblings().css('display', 'none')
    })
  
  $('.models-multi-forms .form-title:first-child').click()

  $('.nav-tabs li').click(function(){
    $(this).addClass('active')
    $(this).siblings().removeClass('active')
    $(`.tab-content ${$(this).children('a').attr('href')}`).addClass('active').siblings().removeClass('active')
  })

  $('.widget-header .accordion-button').click(function(){
    $(this).parents('.widget-box').find('.item').toggleClass('shown')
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


  $('.show-pass').click(function(){
    if($(this).parent().children('input').attr('type') == 'password'){
      $(this).parent().children('input').attr('type', 'text')
    }else{
      $(this).parent().children('input').attr('type', 'password')
    }
  })

  $('[data-toggle="dropdown"]').attr('data-bs-toggle', 'dropdown')

  $('[data-toggle="dropdown"]').next('ul').children('li').addClass('dropdown-item')

  $('.widget-box.collapsed .widget-header .widget-toolbar a').click(function(){
    event.preventDefault();
    $(this).parents('.widget-box').find('.widget-body-inner').slideToggle()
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
  

$(document).ready(function () {
    $('ul.dropdown-menu [data-toggle=dropdown]').on('click', function (event) {
        event.preventDefault();
        event.stopPropagation();
        $(this).parent().siblings().removeClass('open');
        $(this).parent().toggleClass('open');
    });
});

$(document).on('select2:open', () => {
    document.querySelector('.select2-search__field').focus();
});
  /***********************************************************************/
function openForm(evt, formName) {
    evt.preventDefault();
    // Declare all variables
    var i, tabcontent, tablinks;
    let tabcontent_section = document.querySelector('.tabcontent-section');
    tabcontent_section.classList.add('active')
    // Get all elements with class="tabcontent" and hide them
    tabcontent = document.getElementsByClassName("tabcontent");
    
    for (i = 0; i < tabcontent.length; i++) {
        tabcontent[i].style.display = "none";
    }
    
    // Get all elements with class="tablinks" and remove the class "active"
    tablinks = document.getElementsByClassName("tablinks");
    for (i = 0; i < tablinks.length; i++) {
        tablinks[i].className = tablinks[i].className.replace(" active", "");
    }

    // Show the current tab, and add an "active" class to the button that opened the tab
    document.getElementById(formName).style.display = "block";
    evt.currentTarget.className += " active";
}
function openSubForm(evt, formName) {
    evt.preventDefault();
    // Declare all variables
    var i, tabSubcontent, tabSublinks;
    let tabSubContent_section = document.querySelector('.tabSubcontent-section');
    tabSubContent_section.classList.add('active')
    // Get all elements with class="tabSubcontent" and hide them
    tabSubcontent = document.getElementsByClassName("tabSubcontent");
    for (i = 0; i < tabSubcontent.length; i++) {
        tabSubcontent[i].style.display = "none";
    }

    // Get all elements with class="tablinks" and remove the class "active"
    tabSublinks = document.getElementsByClassName("tabSublinks");
    for (i = 0; i < tabSublinks.length; i++) {
        tabSublinks[i].className = tabSublinks[i].className.replace(" active", "");
    }

    // Show the current tab, and add an "active" class to the button that opened the tab
    document.getElementById(formName).style.display = "block";
    evt.currentTarget.className += " active";
}  
// var ctx = document.getElementById('myChart5').getContext('2d');
// var myChart = new Chart(ctx, {
//   type: 'doughnut',
// data: {
//  datasets: [{
// data:[13,9],
// backgroundColor: '#000',
//  label:'توزيع القرارات حسب النوع',
// }],
//  labels:['قرار تعيين','قرار اقالة'],
// },
//  options: {
//                  responsive: true,
// 				legend: {
// 					position: 'top',
// 				},
// 				title: {
// 					display: true,
// 					text: 'توزيع القرارات حسب النوع'
// 				},
// 				animation: {
// 					animateScale: true,
// 					animateRotate: true
// 				}
//              }
//          });