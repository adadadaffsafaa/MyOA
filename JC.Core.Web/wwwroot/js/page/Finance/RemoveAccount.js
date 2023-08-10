//关闭当前页面
function btnCancel() {
    var index = parent.layer.getFrameIndex(window.name);
    parent.layer.close(index);
};

//下单操作
function btnSure() {
    var idArrayString = $("#IdArrayString").val();
    var remarks = $("#Remarks").val();

    $.ajax({
        type: 'POST',
        traditional: true,
        url: '/InstallAccount/RemoveAccount',	//这是后端接口的url
        data: { ids: idArrayString, remarks: remarks },
        success: function (data) {
            if (data) {
                parent.layer.alert("取消完成");
                var index = parent.layer.getFrameIndex(window.name);
                parent.layer.close(index);
            } else {
                parent.layer.alert("取消失败");
            }
        },
    });
}