var networkAccessProveType = "GPS入网证明";

$("#GPS").click(function () {
    networkAccessProveType = $("#GPS").val();
});

$("#IntelligentVideo").click(function () {
    networkAccessProveType = $("#IntelligentVideo").val();
});

$("#GPSAndIntelligentVideo").click(function () {
    networkAccessProveType = $("#GPSAndIntelligentVideo").val();
});

$("#btnSearch").click(function (e) {
    var idArrayStr = $("#IdArrayStr").val();
    var boolFull = $("#BoolFull").val();

    if (boolFull == "true") {

        if (networkAccessProveType == "GPS入网证明") {
            parent.layer.open({
                title: "GPS入网证明",
                offset: 'auto',
                skin: 'demo-class',
                type: 2,
                content: ['/NetworkAccessProve/GPSNetworkAccessProve?idArrayStr=' + idArrayStr],
                area: ['90%', '95%'],
                closeBtn: 1,
                end: function () {
                    $("#table_list").trigger("reloadGrid");
                }
            });
        } else if (networkAccessProveType == "智能视频入网证明") {
            parent.layer.open({
                title: "智能视频入网证明",
                offset: 'auto',
                skin: 'demo-class',
                type: 2,
                content: ['/NetworkAccessProve/IntelligentVideoNetworkAccessProve?idArrayStr=' + idArrayStr],
                area: ['90%', '95%'],
                closeBtn: 1,
                end: function () {
                    $("#table_list").trigger("reloadGrid");
                }
            });
        } else if (networkAccessProveType == "GPS和智能视频入网证明") {
            parent.layer.open({
                title: "GPS和智能视频入网证明",
                offset: 'auto',
                skin: 'demo-class',
                type: 2,
                content: ['/NetworkAccessProve/GPSAndIntelligentVideoNetworkAccessProve?idArrayStr=' + idArrayStr],
                area: ['90%', '95%'],
                closeBtn: 1,
                end: function () {
                    $("#table_list").trigger("reloadGrid");
                }
            });
        }
    } else if (boolFull == "false") {
        parent.layer.alert("没开发");

    }
               
});