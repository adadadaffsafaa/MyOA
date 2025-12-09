
$(document).ready(function () {
    month = $("#Month").val();
    oldFollowUpType = $("#OldFollowUpType").val();
    timeType = $("#TimeType").val();
    createDateTimeStart = $("#DateStart").val();
    createDateTimeEnd = $("#DateEnd").val();
    followUserId = $("#FollowUserId").val();
    year = $("#Year").val();
    var config = {
        title: '列表',
        shrinkToFit: false,//当为ture时，调整列宽度不会改变表格的宽度。当shrinkToFit 为false时，此属性会被忽略
        autowidth: true,//如果为ture时，则当表格在首次被创建时会根据父元素比例重新调整表格宽度
        autoScroll: false,
        frozen: true,
        url: '/PrivateTruckDataAnalysis/GetAlreadyFollowUpDetailsDate?Month=' + month + "&&OldFollowUpType=" + oldFollowUpType + "&&TimeType=" + timeType + "&&CreateDateTimeStart=" + createDateTimeStart + "&&CreateDateTimeEnd=" + createDateTimeEnd + "&&FollowUserId=" + followUserId + "&&Year=" + year,
        colNames: [ '客户全称', '车牌号', '车载号', '跟进人', '跟进时间', '跟进方式', '跟进内容'],
        colModel: [
            { name: 'costomerUnit', index: 'costomerUnit', width: 250, hidden: common.fieldVisible('CustomerUnit') },
            { name: 'carNum', index: 'carNum', width: 120, hidden: common.fieldVisible('CarNum') },
            { name: 'terminalID', index: 'terminalID', width: 140, hidden: common.fieldVisible('TerminalID') },
            { name: 'creator', index: 'creator', width: 80, hidden: common.fieldVisible('Creator') },
            {
                name: 'createDateTime',
                index: 'createDateTime',
                width: 180,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d H:i:s', newformat: 'Y-m-d H:i:s' },
                hidden: common.fieldVisible('CreateDateTime')
            },
            { name: 'followUpType', index: 'followUpType', width: 100,hidden: common.fieldVisible('FollowUpType') },
            { name: 'modifiedContent', index: 'modifiedContent', width: 450, hidden: common.fieldVisible('ModifiedContent') },

        ],
        gridComplete: function () {
           
        },
    };
    JucheapGrid.Load(config);

    $("#btnSearch").bind("click", searchData);
    $("#table_list").setGridHeight($(window).height() * 0.7);
    //冻结列
    $("#table_list").jqGrid('setFrozenColumns');
    $(".frozen-div").css("top", "0px");
    $(".frozen-bdiv").css("top", "38.5px");
});