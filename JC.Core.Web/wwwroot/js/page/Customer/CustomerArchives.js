$("#btnAddSave").click(function () {

    var isIntention = $("input:radio[name='IsIntention']:checked").val();

    var customerUnit = $("#CustomerUnit").val();
    if (common.isEmpty(customerUnit)) {
        layer.msg("客户单位不能为空");
        return false;
    }

    var customerType = $("#CustomerType").val();
    if (common.isEmpty(customerType)) {
        layer.msg("客户类型不能为空");
        return false;
    }

    var principal = $("#Principal").val();
    if (common.isEmpty(principal)) {
        layer.msg("负责人姓名不能为空");
        return false;
    }

    var principalPhone = $("#PrincipalPhone").val();
    if (isIntention == "False" && common.isEmpty(principalPhone)) {
        layer.msg("负责人电话不能为空");
        return false;
    }

    var principalDuty = $("#PrincipalDuty").val();
    if (common.isEmpty(principalDuty)) {
        layer.msg("负责人职位不能为空");
        return false;
    }

    var firstSigner = $("#FirstSigner").val();
    if (isIntention == "False" && common.isEmpty(firstSigner)) {
        layer.msg("第一签约人不能为空");
        return false;
    }

    var firstSigningTime = $("#FirstSigningTime").val();
    if (isIntention == "False" && common.isEmpty(firstSigningTime)) {
        layer.msg("第一签约时间不能为空");
        return false;
    }

    var belongingBusiness = $("#BelongingBusiness").val();
    if (common.isEmpty(belongingBusiness)) {
        layer.msg("所属业务员不能为空");
        return false;
    }

    var nextFollowRemindTerm = $("#NextFollowRemindTerm").val();
    if (common.isEmpty(nextFollowRemindTerm)) {
        layer.msg("下次跟进提醒的期限不能为空");
        return false;
    } else if (parseInt(nextFollowRemindTerm) < 0) {
        layer.msg("下次跟进提醒的期限不能小于零");
        return false;
    } else if (parseInt(nextFollowRemindTerm) == 0) {
        layer.msg("下次跟进提醒的期限不能等于零");
        return false;
    }

    var address = $("#Address").val();
    if (common.isEmpty(address)) {
        layer.msg("地址不能为空");
        return false;
    }

    CustomerArchivesAdd();
});

function CustomerArchivesAdd() {
    $.ajax({
        url: '/CustomerArchives/Add',
        dataType: "json",
        async: true,
        type: "POST",
        data: $('#FromAddCustomerArchives').serialize(),
        success: function (result) {
            if (result == "exist") {
                layer.msg("该客户单位已存在，不允许再次提交保存");
            } else if (result != null) {
                parent.layer.msg('添加成功！');
                var index = parent.layer.getFrameIndex(window.name);
                parent.layer.close(index);
            } else {
                parent.layer.msg('添加失败！');
            }
        },
    });
}

$('#BelongingBusiness').select2({
    placeholder: "请选择所属业务员",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes_User',
        dataType: 'json'
    }
});

$("#BelongingBusiness").on("change", function (e) {
    var belongingBusinessId = $(this).val();
    if (!common.isEmpty(belongingBusinessId)) {
        $("#BelongingBusinessId").val(belongingBusinessId);
        $("#BelongingBusinessExt").val($("#BelongingBusiness").select2("data")[0].text);
    }
    else {
        $("#BelongingBusinessId").val("");
        $("#BelongingBusinessExt").val("");
    }
});

$('#FirstSigner').select2({
    placeholder: "请选择第一签约人",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes_User',
        dataType: 'json'
    }
});

$("#FirstSigner").on("change", function (e) {
    var firstSignerId = $(this).val();
    if (!common.isEmpty(firstSignerId)) {
        $("#FirstSignerId").val(firstSignerId);
        $("#FirstSignerExt").val($("#FirstSigner").select2("data")[0].text);
    }
    else {
        $("#FirstSignerId").val("");
        $("#FirstSignerExt").val("");
    }
});

$('#FirstSigningTime').datetimepicker({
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

$('#ContractStartDate').datetimepicker({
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

$('#ContractExpireDate').datetimepicker({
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

$("#BelongingBusiness").bsSuggest({
    allowNoKeyword: true,
    multiWord: true,
    showHeader: true,
    effectiveFieldsAlias: { typeName: "所属业务员" },
    effectiveFields: ["typeName"],
    getDataMethod: "url",
    url: "/TypeGroup/GetTypes_UserExt",
    idField: "typeCode",
    keyField: "typeName"
}).on('onSetSelectValue', function (e, data) {

}).on('onUnsetSelectValue', function () {

});

$("#CustomerType").bsSuggest({
    allowNoKeyword: true,
    multiWord: true,
    showHeader: true,
    effectiveFieldsAlias: { typeName: "客户类别" },
    effectiveFields: ["typeName"],
    getDataMethod: "url",
    url: "/Type/GetTypeListWithTypeCode?typeGroupCode=UserType&typeGroupName=",
    idField: "typeCode",
    keyField: "typeName"
}).on('onSetSelectValue', function (e, data) {

}).on('onUnsetSelectValue', function () {

});

$("#btnSave").click(function () {
    var isIntention = $("input:radio[name='IsIntention']:checked").val();

    var customerUnit = $("#CustomerUnit").val();
    if (common.isEmpty(customerUnit)) {
        layer.msg("客户单位不能为空");
        return false;
    }

    var customerType = $("#CustomerType").val();
    if (common.isEmpty(customerType)) {
        layer.msg("客户类型不能为空");
        return false;
    }

    var firstSigner = $("#FirstSigner").val();
    if (isIntention == "False" && common.isEmpty(firstSigner)) {
        layer.msg("第一签约人不能为空");
        return false;
    }

    var firstSigningTime = $("#FirstSigningTime").val();
    if (isIntention == "False" && common.isEmpty(firstSigningTime)) {
        layer.msg("第一签约时间不能为空");
        return false;
    }

    var belongingBusiness = $("#BelongingBusiness").val();
    if (common.isEmpty(belongingBusiness)) {
        layer.msg("所属业务员不能为空");
        return false;
    }

    var principal = $("#Principal").val();
    if (common.isEmpty(principal)) {
        layer.msg("负责人姓名不能为空");
        return false;
    }

    var principalPhone = $("#PrincipalPhone").val();
    if (isIntention == "False" && common.isEmpty(principalPhone)) {
        layer.msg("负责人电话不能为空");
        return false;
    }

    var principalDuty = $("#PrincipalDuty").val();
    if (common.isEmpty(principalDuty)) {
        layer.msg("负责人职位不能为空");
        return false;
    }

    var nextFollowRemindTerm = $("#NextFollowRemindTerm").val();
    if (common.isEmpty(nextFollowRemindTerm)) {
        layer.msg("下次跟进提醒的期限不能为空");
        return false;
    } else if (parseInt(nextFollowRemindTerm) < 0) {
        layer.msg("下次跟进提醒的期限不能小于零");
        return false;
    } else if (parseInt(nextFollowRemindTerm) == 0) {
        layer.msg("下次跟进提醒的期限不能等于零");
        return false;
    }

    var address = $("#Address").val();
    if (common.isEmpty(address)) {
        layer.msg("地址不能为空");
        return false;
    }

    // 检查是否有附件上传功能（Edit页面）
    if (typeof selectedFiles !== 'undefined' && selectedFiles.length > 0) {
        var formData = new FormData();
        var form = $('#FromCustomerArchives')[0];

        // 添加表单字段
        $(form).find('input, select, textarea').each(function () {
            var $field = $(this);
            var name = $field.attr('name');
            var type = $field.attr('type');

            if (name && type !== 'file' && type !== 'button' && type !== 'submit') {
                if (type === 'checkbox' || type === 'radio') {
                    if ($field.is(':checked')) {
                        formData.append(name, $field.val());
                    }
                } else {
                    formData.append(name, $field.val() || '');
                }
            }
        });

        // 添加已存在的附件
        var existingAttachmentsJson = $('#existingAttachments').val();
        if (existingAttachmentsJson) {
            formData.append('existingAttachments', existingAttachmentsJson);
        }

        // 添加新上传的文件
        for (var i = 0; i < selectedFiles.length; i++) {
            formData.append('files', selectedFiles[i]);
        }

        // 添加防伪标记
        var token = $('input[name="__RequestVerificationToken"]').val();
        if (token) {
            formData.append('__RequestVerificationToken', token);
        }

        $('#loading').show();

        $.ajax({
            url: '/CustomerArchives/Edit',
            type: 'POST',
            data: formData,
            processData: false,
            contentType: false,
            success: function (result) {
                $('#loading').hide();
                if (result) {
                    parent.layer.msg('保存成功！');
                    var index = parent.layer.getFrameIndex(window.name);
                    parent.layer.close(index);
                } else {
                    parent.layer.msg('保存失败！');
                }
            },
            error: function () {
                $('#loading').hide();
                parent.layer.msg('保存失败！');
            }
        });
    } else {
        // 没有新附件，使用原来的方式
        $.ajax({
            url: '/CustomerArchives/Edit',
            dataType: "json",
            async: true,
            type: "POST",
            data: $('#FromCustomerArchives').serialize(),
            success: function (result) {
                if (result) {
                    parent.layer.msg('保存成功！');
                    var index = parent.layer.getFrameIndex(window.name);
                    parent.layer.close(index);
                } else {
                    parent.layer.msg('保存失败！');
                }
            },
        });
    }
});

$("#btnBack").bind("click", function (e) {
    parent.layer.closeAll();
});