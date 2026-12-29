mergeInto(LibraryManager.library, {
  Gallery_LoadScore: function (gamePtr) {
    var game = gamePtr ? UTF8ToString(gamePtr) : "";
    if (window.GalleryScoreBridge) {
      window.GalleryScoreBridge.load(game || null);
    }
  },
  Gallery_SaveScore: function (payloadJsonPtr) {
    var json = payloadJsonPtr ? UTF8ToString(payloadJsonPtr) : "{}";
    if (window.GalleryScoreBridge) {
      window.GalleryScoreBridge.save(json);
    }
  }
});

