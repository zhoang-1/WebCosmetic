// Scroll to top functionality
const scrollTop = document.getElementById("scrollTop");

window.addEventListener("scroll", () => {
  if (window.pageYOffset > 300) {
    scrollTop.classList.add("show");
  } else {
    scrollTop.classList.remove("show");
  }
});

scrollTop.addEventListener("click", () => {
  window.scrollTo({
    top: 0,
    behavior: "smooth",
  });
});

// Product tabs functionality
const tabs = document.querySelectorAll(".product-tab");
tabs.forEach((tab) => {
  tab.addEventListener("click", function () {
    tabs.forEach((t) => t.classList.remove("active"));
    this.classList.add("active");
  });
});

// Chat bubble click
document.querySelector(".chat-bubble").addEventListener("click", () => {
  window.open("https://wa.me/1234567890", "_blank");
});
