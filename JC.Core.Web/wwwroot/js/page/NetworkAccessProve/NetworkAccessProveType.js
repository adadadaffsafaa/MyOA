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
        }
        else if (networkAccessProveType == "智能视频入网证明") {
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
        }
        else if (networkAccessProveType == "GPS和智能视频入网证明") {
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
    }
    else if (boolFull == "false") {
        var importModal = document.getElementById("gpsNotFullImport");

        if (networkAccessProveType == "GPS入网证明") {
            // 找到模态框元素
            importModal = document.getElementById("gpsNotFullImport");
        }
        else if (networkAccessProveType == "智能视频入网证明") {
            // 找到模态框元素
            importModal = document.getElementById("intelligentVideoNotFullImport");
        }
        else if (networkAccessProveType == "GPS和智能视频入网证明") {
            // 找到模态框元素
            importModal = document.getElementById("gpsAndIntelligentVideoNotFullImport");
        }

        // 使用Bootstrap的JavaScript方法来显示模态框
        if (importModal) {
            $(importModal).modal("show");
        }
    }
               
});

//导入
function Upload() {

    var input = "input-b9";
    var btnUploadName1 = "btnUpload";
    var btnUploadName2 = "btnUpload1";
    var url = "/NetworkAccessProve/GPSNetworkAccessUploadData";
    if (networkAccessProveType == "GPS入网证明") {
        url = "/NetworkAccessProve/GPSNetworkAccessUploadData";
        input = "input-b9";
        btnUploadName1 = "btnUpload";
        btnUploadName2 = "btnUpload1";
    }
    else if (networkAccessProveType == "智能视频入网证明") {
        url = "/NetworkAccessProve/IntelligentVideoNetworkAccessUploadData";
        input = "input-b10";
        btnUploadName1 = "btnUpload2";
        btnUploadName2 = "btnUpload3";
    }
    else if (networkAccessProveType == "GPS和智能视频入网证明") {
        url = "/NetworkAccessProve/GPSAndIntelligentVideoNetworkAccessUploadData";
        input = "input-b11";
        btnUploadName1 = "btnUpload4";
        btnUploadName2 = "btnUpload5";
    }

    $("#" + btnUploadName2).show();
    $("#" + btnUploadName1).hide();
    var height = $(window).height();
    var width = $(window).width();
    var htmlValue = '<div class="loading_masker" style="height:' + height + 'px;width:' + width + 'px;position:fixed;top:0px;left:0px;text-align:center;verticle-align:middle;"><img style="margin-top:400px;" src="https://hf.egongli.net/js/plugins/layer/skin/default/loading-0.gif"><div>';
    $("#aaa").append(htmlValue);

    var fileUpload = $("#" + input).get(0);
    var files = fileUpload.files;
    var data = new FormData();
    for (var i = 0; i < files.length; i++) {
        data.append(files[i].name, files[i]);
    }

    $.ajax({
        type: "POST",
        url: url,
        contentType: false,
        processData: false,
        data: data,
        success: function (index) {
            //console.log("返回的信息：" + message);
            $("#" + btnUploadName1).show();
            $("#" + btnUploadName2).hide();
            if (index.includes("导入成功")) {
                var index1 = parent.layer.getFrameIndex(window.name);
                parent.layer.close(index1);
            }
            alert(index);
        },
        error: function () {
            //debugger
            $("#" + btnUploadName1).show();
            $("#" + btnUploadName2).hide();
            alert("文件上传错误");
        }
    });
}