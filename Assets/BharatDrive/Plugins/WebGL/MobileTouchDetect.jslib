mergeInto(LibraryManager.library, {
  BD_IsMobileTouchBrowser: function () {
    try {
      var hasTouch = ('ontouchstart' in window) || (navigator.maxTouchPoints && navigator.maxTouchPoints > 0);
      var mobileUa = /Android|webOS|iPhone|iPad|iPod|BlackBerry|IEMobile|Opera Mini|Mobile/i.test(navigator.userAgent || '');
      return (mobileUa || (hasTouch && window.innerWidth <= 1366)) ? 1 : 0;
    } catch (e) {
      return 0;
    }
  }
});
