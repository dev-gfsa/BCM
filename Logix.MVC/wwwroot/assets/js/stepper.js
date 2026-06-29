const stepButtons = document.querySelectorAll('.step-button');
const progress = document.querySelector('#progress');
const stepNext = document.querySelectorAll('.next');
const stepPrev = document.querySelectorAll('.prev');

Array.from(stepButtons).forEach((button,index) => {
    button.addEventListener('click', () => {
        progress.setAttribute('value', index * 100 /(stepButtons.length - 1) );//there are 3 buttons. 2 spaces.

        stepButtons.forEach((item, secindex)=>{
            if(index > secindex){
                item.classList.add('done');
            }
            if(index <= secindex){
                item.classList.remove('done');
            }
        })
    })
})

stepNext.forEach((button) => {
    button.addEventListener('click', () => {
        let stepButtonsDone = document.querySelectorAll('.done');
    
        if (stepButtonsDone.length < 3) {
            stepButtons[stepButtonsDone.length + 1].click();
        }
    })
})

stepPrev.forEach((button) => {
    button.addEventListener('click', () => {
        let stepButtonsDone = document.querySelectorAll('.done');
    
        if (stepButtonsDone.length > 0) {
            stepButtonsDone[stepButtonsDone.length - 1].click();
        }
    })
})