//关闭当前页面
function btnCancel() {
    var index = parent.layer.getFrameIndex(window.name);
    parent.layer.close(index);
};

//下单操作
function btnSure() {
    var idArrayString = $("#IdArrayString").val();
    var remarks = $("#Remarks").val();
    var selectTaskType = $("#SelectTaskType").val();
    $('#loading').show();
    layer.msg("正在下单...");
    $.ajax({
        type: 'POST',
        traditional: true,
        url: '/ExitWebTask/AddExitTask',	//这是后端接口的url
        data: { idArrayString: idArrayString, remarks: remarks, selectTaskType: selectTaskType },
        success: function (data) {
            $('#loading').hide();
            if (data) {
                parent.layer.alert("下单完成");
                var index = parent.layer.getFrameIndex(window.name);
                parent.layer.close(index);
            } else {
                parent.layer.alert("下单失败");
            }
        },
    });
}