// Browser side of Telemetry.cs. Runs are sent as text/plain with mode "no-cors": a "simple" request that
// needs no permission from the server (the game never reads the reply), which is also what
// navigator.sendBeacon sends when the page is closing.
mergeInto(LibraryManager.library, {
  MagnetSendRun: function (urlPtr, jsonPtr) {
    var url = UTF8ToString(urlPtr);
    var json = UTF8ToString(jsonPtr);
    try {
      fetch(url, { method: "POST", mode: "no-cors", keepalive: true, body: json, headers: { "Content-Type": "text/plain" } })
        .catch(function () {});
    } catch (e) {}
  },

  // Wakes the free server up (it sleeps after 15 minutes idle) so the first run isn't slow to arrive.
  MagnetWake: function (urlPtr) {
    try {
      fetch(UTF8ToString(urlPtr), { mode: "no-cors" }).catch(function () {});
    } catch (e) {}
  },

  // Keeps the run in progress; if the page is closed, it is sent with sendBeacon (which survives the close).
  MagnetSetPendingRun: function (urlPtr, jsonPtr) {
    var json = UTF8ToString(jsonPtr);
    window.magnetPendingRun = json ? { url: UTF8ToString(urlPtr), json: json } : null;
    if (!window.magnetPageHideHooked) {
      window.magnetPageHideHooked = true;
      window.addEventListener("pagehide", function () {
        var pending = window.magnetPendingRun;
        window.magnetPendingRun = null;
        if (!pending) return;
        try {
          navigator.sendBeacon(pending.url, new Blob([pending.json], { type: "text/plain" }));
        } catch (e) {}
      });
    }
  },
});
