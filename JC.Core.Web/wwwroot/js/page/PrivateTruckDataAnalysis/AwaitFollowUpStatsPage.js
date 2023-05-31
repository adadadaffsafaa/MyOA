$("#firstYear").click(function () {
    var month = $("#Month").val();
    awaitFollowUp(month, 3, false);
});

$("#secondYear").click(function () {
    var month = $("#Month").val();
    awaitFollowUp(month, 2, false);
});

$("#thirdYear").click(function () {
    var month = $("#Month").val();
    awaitFollowUp(month, 1, false);
});

$("#fourthYear").click(function () {
    var month = $("#Month").val();
    awaitFollowUp(month, 0, false);
});

$("#nextFollowTimeWillExpireTotal").click(function () {
    var month = $("#Month").val();
    awaitFollowUp(month, 0, true);
});
function awaitFollowUp(month, frontFewYear, isOnNextTimePayDate) {
     parent.layer.open({
         title: month + "月份待跟进明细页面",
         offset: 'auto',
         skin: 'demo-class',
         type: 2,
         content: ['/PrivateTruckDataAnalysis/AwaitFollowUpDetailsPage?month=' + month + "&&frontFewYear=" + frontFewYear + "&&isOnNextTimePayDate=" + isOnNextTimePayDate],
         area: ['95%', '90%'],
         closeBtn: 1,
         end: function () {
             $("#table_list").trigger("reloadGrid");
         }
     });
}

$(document).ready(function () {
    var month = $("#Month").val();
    $.ajax({
        url: "/PrivateTruckDataAnalysis/GetBasicInformationNextTimePayDateMonthCount?month=" + month,    //请求的url地址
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
        url: "/PrivateTruckDataAnalysis/GetBasicInformationNextFollowTimeCount?month=" + month,    //请求的url地址
        dataType: "json",   //返回格式为json
        async: true,//请求是否异步，默认为异步，这也是ajax重要特性
        type: "GET",   //请求方式
        success: function (req) {
            $("#nextFollowTimeWillExpireTotal").text(req);
        },
    });
});