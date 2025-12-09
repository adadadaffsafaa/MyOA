var selectedFile = null;

//获取车牌号
$("#CarNum").bsSuggest({
    allowNoKeyword: true,
    multiWord: true,
    showHeader: true,
    effectiveFieldsAlias: { carNum: "车牌号" },
    effectiveFields: ["carNum"],
    getDataMethod: "url",
    url: "/ExitWebProve/GetExitWebCarNum?CarName=",
    idField: "typeCode",
    keyField: "carNum"
}).on('onSetSelectValue', function (e, data) {
    if (data.id != null) {
        $.ajax({
            url: "/ExitWebProve/GetExitWebCarNumDate?id=" + data.id,    //请求的url地址
            dataType: "json",   //返回格式为json
            async: true,//请求是否异步，默认为异步，这也是ajax重要特性
            type: "POST",   //请求方式
            success: function (data) {
                $("#NetworkAccessDate").val(data.networkAccessDate);
                $("#LastOnlineDate").val(data.lastOnlineDate);
                $("#CarOwner").val(data.carOwner);
            },
        });
    }

}).on('onUnsetSelectValue', function () {
});

$('#NetworkAccessDate').datetimepicker({
    format: 'yyyy-mm-dd',
    language: 'zh-CN',
    weekStart: 1,
    todayBtn: 1,
    autoclose: 1,
    todayHighlight: 1,
    startView: 2,
    minView: 2,
    forceParse: 0
});

$('#LastOnlineDate').datetimepicker({
    format: 'yyyy-mm-dd',
    language: 'zh-CN',
    weekStart: 1,
    todayBtn: 1,
    autoclose: 1,
    todayHighlight: 1,
    startView: 2,
    minView: 2,
    forceParse: 0
});

var proveRemarksMaxLength = 33;
function updateProveRemarksCounter() {
    var $proveRemarks = $("#ProveRemarks");
    var currentLength = ($proveRemarks.val() || "").length;
    var isOver = currentLength > proveRemarksMaxLength;
    $("#proveRemarksCounter")
        .text(currentLength + "/" + proveRemarksMaxLength)
        .toggleClass("text-danger", isOver);
    $proveRemarks.closest(".form-group").toggleClass("has-error", isOver);
}
$("#ProveRemarks").on("input", updateProveRemarksCounter);
updateProveRemarksCounter();

$("#btnAddSave").click(function (e) {
    var carNum = $("#CarNum").val();
    if (common.isEmpty(carNum)) {
        layer.msg("车牌号不能为空");
        return false;
    }

    var fillingName = $("#FillingName").val();
    if (common.isEmpty(fillingName)) {
        layer.msg("填表人不能为空");
        return false;
    }

    // 备注（证明打印）长度校验
    var proveRemarks = $("#ProveRemarks").val();
    if (!common.isEmpty(proveRemarks) && proveRemarks.length > 33) {
        layer.msg("备注（证明打印）长度不能超过33个字符");
        return false;
    }

    $.ajax({
        url: '/ExitWebProve/EditDate',
        dataType: "json",
        async: true,
        type: "POST",
        data: $('#FromEdit').serialize(),
        success: function (result) {
            if (result.success) {
                parent.layer.msg('编辑成功！');
                var index = parent.layer.getFrameIndex(window.name);
                parent.layer.close(index);
            } else {
                parent.layer.msg(result.message);
            }
        },
    });
});

$("#btnBack").bind("click", function (e) {
    var index = parent.layer.getFrameIndex(window.name);
    parent.layer.close(index);
});