
// =========================================
// CAROUSEL FUNCTIONALITY
// =========================================
const track = document.querySelector('.carousel-track');
const slides = Array.from(track.children);
const nextButton = document.querySelector('.carousel-button.next');
const prevButton = document.querySelector('.carousel-button.prev');
const slideWidth = slides[0].getBoundingClientRect().width; // Lấy chiều rộng của một slide

let slideIndex = 0; // Bắt đầu từ slide đầu tiên

// Hàm chuyển slide
const moveToSlide = (track, currentSlide, targetSlide) => {
    track.style.transform = 'translateX(-' + targetSlide.style.left + ')';
    currentSlide.classList.remove('current-slide');
    targetSlide.classList.add('current-slide');
};

// Đặt vị trí ban đầu cho các slide (ngang hàng)
const setSlidePosition = (slide, index) => {
    slide.style.left = slideWidth * index + 'px';
};
slides.forEach(setSlidePosition);

// Khi click nút Next
nextButton.addEventListener('click', () => {
    slideIndex++;
    if (slideIndex >= slides.length) { // Nếu đến cuối, quay lại đầu
        slideIndex = 0;
    }
    track.style.transform = 'translateX(-' + (slideWidth * slideIndex) + 'px)';
});

// Khi click nút Prev
prevButton.addEventListener('click', () => {
    slideIndex--;
    if (slideIndex < 0) { // Nếu đến đầu, quay lại cuối
        slideIndex = slides.length - 1;
    }
    track.style.transform = 'translateX(-' + (slideWidth * slideIndex) + 'px)';
});

// Tự động chuyển slide sau mỗi 5 giây (tùy chọn)
setInterval(() => {
    nextButton.click(); // Giả lập click nút next
}, 5000); // 5000 miligiây = 5 giây

// =========================================
// COUNTDOWN FUNCTIONALITY (Tích hợp lại cho từng banner)
// =========================================

// Hàm chung để cập nhật đếm ngược, nhận vào targetDate và IDs của các span
function setupCountdown(targetDateString, hoursId, minutesId, secondsId) {
    const targetDate = new Date(targetDateString).getTime();

    const update = () => {
        const now = new Date().getTime();
        const distance = targetDate - now;

        if (distance < 0) {
            document.getElementById(hoursId).parentNode.innerHTML = "SỰ KIỆN ĐÃ KẾT THÚC!";
            return;
        }

        const totalSeconds = Math.floor(distance / 1000);
        const hours = Math.floor(totalSeconds / (60 * 60));
        const minutes = Math.floor((totalSeconds % (60 * 60)) / 60);
        const seconds = Math.floor(totalSeconds % 60);

        const formatNumber = (num) => String(num).padStart(2, '0');

        document.getElementById(hoursId).textContent = formatNumber(hours);
        document.getElementById(minutesId).textContent = formatNumber(minutes);
        document.getElementById(secondsId).textContent = formatNumber(seconds);
    };

    update(); // Gọi lần đầu ngay lập tức
    return setInterval(update, 1000); // Trả về ID của interval để có thể dừng nếu cần
}

// Khởi tạo đếm ngược cho từng banner
const countdownIntervalIphone = setupCountdown("2025-12-25T10:00:00", "hours-iphone", "minutes-iphone", "seconds-iphone");
const countdownIntervalIpad = setupCountdown("2025-12-28T14:30:00", "hours-ipad", "minutes-ipad", "seconds-ipad");
const countdownIntervalAirpods = setupCountdown("2025-12-05T09:00:00", "hours-airpods", "minutes-airpods", "seconds-airpods");

