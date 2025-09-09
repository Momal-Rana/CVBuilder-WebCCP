document.addEventListener('DOMContentLoaded', function () {
    const questions = document.querySelectorAll('.quiz-question');
    const form = document.getElementById('quiz-form');
    let currentQuestionIndex = 0;

    // Function to show a specific question
    function showQuestion(index) {
        questions.forEach((question, i) => {
            if (i === index) {
                question.classList.add('active');
            } else {
                question.classList.remove('active');
            }
        });
    }

    // Add event listener to the form to listen for clicks on radio buttons
    form.addEventListener('click', function (e) {
        // We only care about clicks on radio buttons
        if (e.target.type === 'radio') {

            // Use a short delay to let the user see their selection
            setTimeout(() => {
                const nextQuestionIndex = currentQuestionIndex + 1;

                if (nextQuestionIndex < questions.length) {
                    // If there's a next question, show it
                    currentQuestionIndex = nextQuestionIndex;
                    showQuestion(currentQuestionIndex);
                } else {
                    // If it's the last question, submit the form
                    form.submit();
                }
            }, 300); // 300 millisecond delay
        }
    });

    // Show the first question initially
    showQuestion(currentQuestionIndex);
});