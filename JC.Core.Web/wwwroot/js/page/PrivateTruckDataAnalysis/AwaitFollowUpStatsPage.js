$("#firstYear").click(function () {
    var month = $("#Month").val();
    var year = $("#Year").val();
    awaitFollowUp(month, 3, false, year);
});

$("#secondYear").click(function () {
    var month = $("#Month").val();
    var year = $("#Year").val();
    awaitFollowUp(month, 2, false, year);
});

$("#thirdYear").click(function () {
    var month = $("#Month").val();
    var year = $("#Year").val();
    awaitFollowUp(month, 1, false, year);
});

$("#fourthYear").click(function () {
    var month = $("#Month").val();
    var year = $("#Year").val();
    awaitFollowUp(month, 0, false, year);
});

$("#nextFollowTimeWillExpireTotal").click(function () {
    var month = $("#Month").val();
    var year = $("#Year").val();
    awaitFollowUp(month, 0, true, year);
});
function awaitFollowUp(month, frontFewYear, isOnNextTimePayDate, year) {
     parent.layer.open({
         title: month + "月份待跟进明细页面",
         offset: 'auto',
         skin: 'demo-class',
         type: 2,
         content: ['/PrivateTruckDataAnalysis/AwaitFollowUpDetailsPage?month=' + month + "&&frontFewYear=" + frontFewYear + "&&isOnNextTimePayDate=" + isOnNextTimePayDate + "&&year=" + year],
         area: ['95%', '90%'],
         closeBtn: 1,
         end: function () {
             $("#table_list").trigger("reloadGrid");
         }
     });
}

$(document).ready(function () {
    var month = $("#Month").val();
    var year = $("#Year").val();
    $.ajax({
        url: "/PrivateTruckDataAnalysis/GetBasicInformationNextTimePayDateMonthCount?month=" + month + "&&year=" + year,    //请求的url地址
        dataType: "json",   //返回格式为json
        async: true,//请求是否异步，默认为异步，这也是ajax重要特性
        type: "GET",   //请求方式
        success: function (req) {
            $("#fourthYear").text(req[0].yearAwaitFollowUpCount);
            $("#thirdYear").text(req[1].yearAwaitFollowUpCount);
            $("#secondYear").text(req[2].yearAwaitFollowUpCount);
            $("#firstYear").text(req[3].yearAwaitFollowUpCount);
        },
    });
    $.ajax({
        url: "/PrivateTruckDataAnalysis/GetBasicInformationNextFollowTimeCount?month=" + month + "&&year=" + year,    //请求的url地址
        dataType: "json",   //返回格式为json
        async: true,//请求是否异步，默认为异步，这也是ajax重要特性
        type: "GET",   //请求方式
        success: function (req) {
            $("#nextFollowTimeWillExpireTotal").text(req);
        },
    });
});