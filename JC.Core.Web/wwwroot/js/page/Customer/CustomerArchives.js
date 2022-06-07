$("#btnAddSave").click(function () {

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
    if (common.isEmpty(principalPhone)) {
        layer.msg("负责人电话不能为空");
        return false;
    }

    var principalDuty = $("#PrincipalDuty").val();
    if (common.isEmpty(principalDuty)) {
        layer.msg("负责人职位不能为空");
        return false;
    }

    var firstSignatory = $("#FirstSignatory").val();
    if (common.isEmpty(firstSignatory)) {
        layer.msg("第一签约人不能为空");
        return false;
    }

    var firstSignTime = $("#FirstSignTime").val();
    if (common.isEmpty(firstSignTime)) {
        layer.msg("第一签约时间不能为空");
        return false;
    }

    var belongingBusiness = $("#BelongingBusiness").val();
    if (common.isEmpty(belongingBusiness)) {
        layer.msg("所属业务员不能为空");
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
            if (result != null) {
                parent.layer.msg('添加成功！');
                var index = parent.layer.getFrameIndex(window.name);
                parent.layer.close(index);
            } else {
                parent.layer.msg('添加失败！');
            }
        },
    });
}

$("#btnSave").click(function () {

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
    if (common.isEmpty(principalPhone)) {
        layer.msg("负责人电话不能为空");
        return false;
    }

    var principalDuty = $("#PrincipalDuty").val();
    if (common.isEmpty(principalDuty)) {
        layer.msg("负责人职位不能为空");
        return false;
    }

    var firstSignatory = $("#FirstSignatory").val();
    if (common.isEmpty(firstSignatory)) {
        layer.msg("第一签约人不能为空");
        return false;
    }

    var firstSignTime = $("#FirstSignTime").val();
    if (common.isEmpty(firstSignTime)) {
        layer.msg("第一签约时间不能为空");
        return false;
    }

    var belongingBusiness = $("#BelongingBusiness").val();
    if (common.isEmpty(belongingBusiness)) {
        layer.msg("所属业务员不能为空");
        return false;
    }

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
    parent.layer.closeAll();
});

$("#btnSaveCheck").click(function () {
    $.ajax({
        url: '/CustomerArchives/Edit',
        dataType: "json",
        async: true,
        type: "POST",
        data: $('#FromCustomerArchives').serialize(),
        success: function (result) {
            if (result) {
                parent.layer.msg('保存成功！');
                common.FormDisable(true);
               

            } else {
                parent.layer.msg('保存失败！');
            }
        },
    });
    parent.layer.closeAll();
});

$("#btnBack").bind("click", function (e) {
    parent.layer.closeAll();
});

$("#btnBack").bind("click", function (e) {
    parent.layer.closeAll();
});

